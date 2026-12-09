using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OI.Common.Exceptions;
using OI.Common.Extensions.Comparison;
using OI.Data.Contexts;
using OI.Data.Helpers;
using OI.Data.Model.Orders;
using OI.Data.Translators.Internal_Models.Order;
using OI.Data.Translators.Order;
using OI.Glue.Models.Common;
using OI.Glue.Models.Orders;
using OI.Glue.Repos;
using Order = OI.Data.Model.Orders.Order;
using OrderItem = OI.Data.Model.Orders.OrderItem;
using OrderItemCharacteristic = OI.Data.Model.Orders.OrderItemCharacteristic;
using OrderItemOption = OI.Data.Model.Orders.OrderItemOption;

namespace OI.Data.Repos.Orders;

internal class OrderRepo(OiServiceDbContext serviceDbContext) : BaseEfRepo<OiServiceDbContext,Order>(serviceDbContext), IOrderRepo
{
    /// <inheritdoc cref="IOrderRepo.GetOrderAsync"/>
    public async Task<IOrder?> GetOrderAsync(Guid orderId, CancellationToken token = default)
    {
        Order? result = await DbContext.Orders
            .Where(o => o.Id == orderId)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi=>oi.Options)
            .Include(o=>o.OrderItems)
            .ThenInclude(oi=>oi.Characteristics)
            .AsSplitQuery()
            .FirstOrDefaultAsync(token);

        return result.Translate();
    }

    /// <inheritdoc cref="IOrderRepo.GetNextOrderNumberAsync"/>
    public async Task<int> GetNextOrderNumberAsync(CancellationToken cancellationToken = default)
    {
        int orderNumber = 10;
        try
        {
            OrderCounter? counter = await DbContext.OrderCounters.FirstOrDefaultAsync(cancellationToken);
            if (counter != null)
            {
                orderNumber = counter.NextOrderNumber;
                counter.NextOrderNumber++;
                counter.Modified = DateTime.UtcNow;
                DbContext.OrderCounters.Update(counter);
            }
            else
            {
                counter = new OrderCounter
                {
                    NextOrderNumber = orderNumber + 1,
                    Modified = DateTime.UtcNow,
                    Created = DateTime.UtcNow
                };
                DbContext.OrderCounters.Add(counter);
            }
            await SaveAsync(cancellationToken);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return orderNumber;
    }

    /// <inheritdoc cref="IOrderRepo.CreateOrderAsync"/>
    public async Task<IOrder> CreateOrderAsync(ICreateOrder request, int orderNumber, bool isPending, string userCreating, CancellationToken cancellationToken = default)
    {
        Order order = new()
        {
            Id = Guid.NewGuid(),
            OrderNumber = orderNumber,
            OrderDate = request.OrderDate ?? DateTime.UtcNow,
            CompletedDate = null,
            IsPending = isPending,
            PoNumber = request.PoNumber,
            Terms = request.Terms,
            Via = request.Via,
            CustomerId = request.CustomerId,
            BillingAddress1 = request.BillingAddress1,
            BillingAddress2 = request.BillingAddress2,
            BillingCity = request.BillingCity,
            BillingStateCode = request.BillingStateCode,
            BillingZipCode = request.BillingZipCode,
            ShippingAddress1 = request.ShippingAddress1,
            ShippingAddress2 = request.ShippingAddress2,
            ShippingCity = request.ShippingCity,
            ShippingStateCode = request.ShippingStateCode,
            ShippingZipCode = request.ShippingZipCode,
            SubTotal = request.SubTotal ?? 0m,
            Shipping = request.Shipping ?? 0m,
            Tax = request.Tax ?? 0m,
            Total = request.Total ?? 0m,
            OrderItems = [],
            Created = DateTime.UtcNow,
            CreatedBy = userCreating,
            Notes = request.Notes
        };
        if (request.OrderItems != null && request.OrderItems.Any())
        {
            foreach (ICreateOrderItem createOrderItemRequest in request.OrderItems)
            {
                Model.Orders.OrderItem newItem = CreateOrderItem(createOrderItemRequest, order.Id);
                order.OrderItems.Add(newItem);
            }
        }

        await InsertAsync(order, cancellationToken);
        await SaveAsync(cancellationToken);

        // The customer is not part of the insert, so load it for the returned order.
        if (order.CustomerId.HasValue && order.Customer == null)
        {
            await DbContext.Entry(order).Reference(o => o.Customer).LoadAsync(cancellationToken);
        }

        return order.Translate()!;
    }

    /// <inheritdoc cref="IOrderRepo.FindPagedOrderRecordsAsync"/>
    public async Task<IEnumerable<IOrderSearch>> FindPagedOrderRecordsAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(pageNumber, 1);
        pageSize = Math.Max(pageSize, 1);
        int skip = (int)Math.Min((long)pageSize * (pageNumber - 1), int.MaxValue);
        Dictionary<string, IFilterMetaData[]> postFilter = new();

        if (filterCriteria != null)
        {
            if (filterCriteria.ContainsKey("customerName"))
            {
                IFilterMetaData[] criterion = filterCriteria["customerName"];
                filterCriteria.Remove("customerName");
                postFilter.Add("CustomerName",criterion);
            }
            if (filterCriteria.ContainsKey("phoneNumber"))
            {
                IFilterMetaData[] criterion = filterCriteria["phoneNumber"];
                filterCriteria.Remove("phoneNumber");
                postFilter.Add("PhoneNumber",criterion);
            }
            if (filterCriteria.ContainsKey("status"))
            {
                IFilterMetaData[] criterion = filterCriteria["status"];
                filterCriteria.Remove("status");
                postFilter.Add("StatusAsString",criterion);
            }

        }

        IQueryable<Order> filtered = await DbContext.Orders.BuildFilterQueryAsync(filterCriteria!, cancellationToken);
        filtered = filtered.Where(o => o.CanceledDate == null);
        try
        {
            List<IOrderSearch> orders = await filtered
                .Include(o=>o.Customer)
                .Include(o=>o.OrderItems)
                .OrderByDescending(c => c.OrderDate)
                .ThenBy(c=>c.Customer!.LastName)
                .ThenBy(c => c.Customer!.FirstName)
                .ThenBy(c => c.Id)
                .Skip(skip)
                .Take(pageSize)
                .ToSearchResult()//rework this to not be the whole order object - just search result object
                .Cast<IOrderSearch>()
                .ToListAsync(cancellationToken);
            if (postFilter.Keys.Count > 1)
            {
                IQueryable<IOrderSearch> temp = await orders.AsQueryable().BuildFilterQueryAsync(postFilter, cancellationToken);
                List<IOrderSearch> postResult = temp
                    .OrderByDescending(os=>os.OrderDate)
                    .ThenBy(os=>os.CustomerName)
                    .ThenBy(os=>os.Status)
                    .ToList();
                orders = postResult;
            }
            return orders;

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    /// <inheritdoc cref="IOrderRepo.GetOrdersCountAsync"/>
    public async Task<long> GetOrdersCountAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null,CancellationToken cancellationToken = default)
    {
        IQueryable<Order> filtered = await DbContext.Orders.BuildFilterQueryAsync(filterCriteria!, cancellationToken);
        filtered = filtered.Where(o => o.CanceledDate == null);
        return await filtered.LongCountAsync(cancellationToken);
    }

    /// <inheritdoc cref="IOrderRepo.UpdateOrder"/>
    public async Task UpdateOrder(IUpdateOrder request, string userUpdating, CancellationToken cancellationToken = default)
    {
        Order? order = await DbContext.Orders
            .Where(o => o.Id == request.Id)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi=>oi.Options)
            .Include(o=>o.OrderItems)
            .ThenInclude(oi=>oi.Characteristics)
            .AsSplitQuery()//so the result set do not grow huge
            .FirstOrDefaultAsync(cancellationToken);

        if (order == null)
        {
            throw new RequiredObjectException("invalid order id");
        }

        order.OrderDate = request.OrderDate ?? DateTime.UtcNow;
        order.PoNumber = request.PoNumber;
        order.Terms = request.Terms;
        order.Via = request.Via;
        order.CustomerId = request.CustomerId;
        order.BillingAddress1 = request.BillingAddress1;
        order.BillingAddress2 = request.BillingAddress2;
        order.BillingCity = request.BillingCity;
        order.BillingStateCode = request.BillingStateCode;
        order.BillingZipCode = request.BillingZipCode;
        order.ShippingAddress1 = request.ShippingAddress1;
        order.ShippingAddress2 = request.ShippingAddress2;
        order.ShippingCity = request.ShippingCity;
        order.ShippingStateCode = request.ShippingStateCode;
        order.ShippingZipCode = request.ShippingZipCode;
        order.SubTotal = request.SubTotal ?? 0m;
        order.Shipping = request.Shipping ?? 0m;
        order.Tax = request.Tax ?? 0m;
        order.Total = request.Total ?? 0m;
        order.Modified = DateTime.UtcNow;
        order.ModifiedBy = userUpdating;
        order.EstimateId = request.EstimateReportId.IsNotEmpty() ? request.EstimateReportId : null; //tech debt - if this overwrites a previous estimate id, we should delete the old estimate record from the system - should be handled in the service/manager layer.
        order.OrderId ??= request.OrderReportId;
        order.InvoiceId ??= request.InvoiceReportId;
        order.Notes = request.Notes;
        if (request.OrderItems != null && request.OrderItems.Any())
        {
            foreach (ICreateOrderItem createOrderItemRequest in request.OrderItems)
            {
                OrderItem convertedItem = CreateOrderItem(createOrderItemRequest, order.Id);
                OrderItem? foundItem = order.OrderItems!.FirstOrDefault(o =>o.Id == createOrderItemRequest.Id);
                if (foundItem != null)
                {
                    foundItem.Quantity = convertedItem.Quantity;
                    foundItem.Total = convertedItem.Total;

                }
                else
                {
                    await DbContext.OrderItems.AddAsync(convertedItem, cancellationToken);
                }
            }
        }

        await SaveAsync(cancellationToken);
        if (request.OrderItems!.Count() != order.OrderItems!.Count())
        {
            order = await DbContext.Orders
                .Where(o => o.Id == request.Id)
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(cancellationToken);
            if (order!.OrderItems == null)
            {
                return;
            }

            List<OrderItem> itemsToRemove = [];
            foreach (OrderItem orderOrderItem in order.OrderItems!)
            {
                bool missing = request.OrderItems!.FirstOrDefault(o => o.ProductId == orderOrderItem.ProductId) == null;
                if (missing)
                {
                    itemsToRemove.Add(orderOrderItem);
                }
            }
            foreach (OrderItem item in itemsToRemove)
            {
                order.OrderItems.Remove(item);
            }
            await SaveAsync(cancellationToken);
        }
    }

    /// <inheritdoc cref="IOrderRepo.SetCancelationDataForOrderAsync"/>
    public async Task SetCancelationDataForOrderAsync(Guid id, string clientContextDisplayName, CancellationToken token)
    {
        Order? order = await DbContext.Orders
            .Where(o => o.Id == id)
            .FirstOrDefaultAsync(token);

        if (order == null)
        {
            throw new RequiredObjectException("invalid order id");
        }

        order.CanceledDate = DateTime.UtcNow;
        order.CanceledBy = clientContextDisplayName;

        await SaveAsync(token);
    }

    /// <inheritdoc cref="IOrderRepo.FindPagedCanceledOrderRecordsAsync"/>
    public async Task<IEnumerable<IOrderSearch>> FindPagedCanceledOrderRecordsAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(pageNumber, 1);
        pageSize = Math.Max(pageSize, 1);
        int skip = (int)Math.Min((long)pageSize * (pageNumber - 1), int.MaxValue);

        IQueryable<Order> filtered = await DbContext.Orders.BuildFilterQueryAsync(filterCriteria!, cancellationToken);
        filtered = filtered.Where(o => o.CanceledDate != null);
        List<IOrderSearch> orders = await filtered
            .Include(o=>o.Customer)
            .Include(o=>o.OrderItems)
            .OrderBy(c => c.Customer!.LastName)
            .ThenBy(c => c.Customer!.FirstName)
            .ThenBy(c => c.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToSearchResult()//rework this to not be the whole order object - just search result object
            .Cast<IOrderSearch>()
            .ToListAsync(cancellationToken);
        return orders;

    }

    /// <inheritdoc cref="IOrderRepo.GetCanceledOrdersCountAsync"/>
    public async Task<long> GetCanceledOrdersCountAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null,CancellationToken cancellationToken = default)
    {
        IQueryable<Order> filtered = await DbContext.Orders.BuildFilterQueryAsync(filterCriteria!, cancellationToken);
        filtered = filtered.Where(o => o.CanceledDate != null);
        return await filtered.LongCountAsync(cancellationToken);
    }

    /// <inheritdoc cref="IOrderRepo.CompleteOrderAsync"/>
    public async Task CompleteOrderAsync(Guid id, DateTime completedDate, string completedByUserName, CancellationToken token = default)
    {
        Order? order = await DbContext.Orders
            .Where(o => o.Id == id)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(token);

        if (order == null)
        {
            throw new RequiredObjectException("invalid order id");
        }
        order.CompletedDate = completedDate;
        order.CompletedBy = completedByUserName;
        await SaveAsync(token);
    }

    /// <inheritdoc cref="IOrderRepo.GetAllOrdersInShortVersion"/>
    public async Task<IEnumerable<IOrderSearch>> GetAllOrdersInShortVersion(OrderStatus status = OrderStatus.None,
        Guid? customerId = null,
        DateTime? start = null,
        DateTime? end = null,
        CancellationToken token = default)
    {
        IQueryable<Order> query = DbContext.Orders
            .Where(HasStatus(status));

        if (customerId.HasValue)
        {
            query = query.Where(o => o.CustomerId == customerId.Value);
        }
        if (start.HasValue)
        {
            DateTime startDay = start.Value.Date;               // midnight at the start of that day
            query = query.Where(o => o.Created > startDay);
        }

        if (end.HasValue)
        {
            DateTime dayAfterEnd = end.Value.Date.AddDays(1);   // midnight at the start of the next day
            query = query.Where(o => o.Created < dayAfterEnd);
        }

        List<IOrderSearch> orders = await query
            .OrderBy(o => o.Customer!.FirstName)
            .ThenBy(o => o.Customer!.LastName)
            .ThenBy(o => o.OrderNumber)
            .Select(o => new OrderSearch
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId ?? Guid.Empty,
                CustomerName = (o.Customer != null ? o.Customer.FirstName + " " : string.Empty)
                               + (o.Customer != null ? o.Customer.LastName : string.Empty),
                PhoneNumber = o.Customer != null ? o.Customer.PhoneNumber : string.Empty,
                OrderDate = o.OrderDate,
                CompletedDate = o.CompletedDate,
                Total = o.Total,
                IsPending = o.IsPending,
                Status =
                    o.CanceledDate != null  ? OrderStatus.Canceled  :
                    o.EstimateId == null    ? OrderStatus.Quoted    :
                    o.OrderId == null       ? OrderStatus.Estimated :
                    o.CompletedDate == null ? OrderStatus.Ordered   :
                    o.InvoiceId == null     ? OrderStatus.Completed :
                    OrderStatus.Invoiced
            })
            .Cast<IOrderSearch>()
            .ToListAsync(token);
        return orders;
    }

    /// <summary>
    /// Creates an expression that selects orders matching the specified status or all if the status is <see cref="OrderStatus.None"/>.
    /// </summary>
    /// <param name="s">The order status to match.</param>
    /// <returns>An expression that matches orders in the specified status.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The status is not a defined <see cref="T:OI.Data.OrderStatus"/>.</exception>
    private static Expression<Func<Order, bool>> HasStatus(OrderStatus s) => s switch
    {
        OrderStatus.None      => o => true,   // no filtering: every record matches
        OrderStatus.Canceled  => o => o.CanceledDate != null,
        OrderStatus.Quoted    => o => o.CanceledDate == null && o.EstimateId == null,
        OrderStatus.Estimated => o => o.CanceledDate == null && o.EstimateId != null && o.OrderId == null,
        OrderStatus.Ordered   => o => o.CanceledDate == null && o.EstimateId != null && o.OrderId != null && o.CompletedDate == null,
        OrderStatus.Completed => o => o.CanceledDate == null && o.EstimateId != null && o.OrderId != null && o.CompletedDate != null && o.InvoiceId == null,
        OrderStatus.Invoiced  => o => o.CanceledDate == null && o.EstimateId != null && o.OrderId != null && o.CompletedDate != null && o.InvoiceId != null,
        _ => throw new ArgumentOutOfRangeException(nameof(s), s, "Unknown order status.")
    };

    /// <summary>
    /// creates an order item
    /// </summary>
    /// <param name="request"></param>
    /// <param name="orderId"></param>
    /// <returns></returns>
    private static Model.Orders.OrderItem CreateOrderItem(ICreateOrderItem request, Guid orderId)
    {
        Model.Orders.OrderItem temp = new Model.Orders.OrderItem()
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            OrderId = orderId,
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            Price = request.Price ?? decimal.Zero,
            Cost = request.Cost ?? decimal.Zero,
            Quantity = request.Quantity ?? 0,
            Total = request.Total ?? (request.Price ?? decimal.Zero) * (request.Quantity ?? 0),
            NonTaxable = request.NonTaxable,
            Created = DateTime.UtcNow
        };

        temp.Options = CreateOptions(request.Options, temp.Id);
        temp.Characteristics = CreateCharacteristic(request.Characteristics,temp.Id); 
        return temp;
    }

    private static ICollection<Model.Orders.OrderItemCharacteristic> CreateCharacteristic(IEnumerable<IOrderItemCharacteristic>? requestCharacteristics,Guid orderItemId)
    {
        List<Model.Orders.OrderItemCharacteristic> returnValue = [];
        if (requestCharacteristics != null && requestCharacteristics.Any())
        {
            returnValue.AddRange(requestCharacteristics.Select(itemOption => new OrderItemCharacteristic()
            {
                Id = Guid.NewGuid(),
                OrderItemId = orderItemId,
                ProductCharacteristicId = itemOption.ProductCharacteristicId,
                ProductId = itemOption.ProductId,
                Name = itemOption.Name,
                Value = itemOption.Value
            }));
        }
        return returnValue;
    }

    private static ICollection<Model.Orders.OrderItemOption> CreateOptions(IEnumerable<IOrderItemOption>? requestOptions,Guid orderItemId)
    {
        List<Model.Orders.OrderItemOption> returnValue = [];
        if (requestOptions != null && requestOptions.Any())
        {
            returnValue.AddRange(requestOptions.Select(itemOption => new OrderItemOption()
            {
                Id = Guid.NewGuid(),
                OrderItemId = orderItemId,
                ProductOptionId = itemOption.ProductOptionId,
                OptionId = itemOption.OptionId,
                ProductId = itemOption.ProductId,
                Name = itemOption.Name,
                Price = itemOption.Price
            }));
        }
        return returnValue;
    }
}
