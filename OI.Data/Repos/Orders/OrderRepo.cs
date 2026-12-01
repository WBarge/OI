using Microsoft.EntityFrameworkCore;
using OI.Common.Exceptions;
using OI.Common.Extensions.Comparison;
using OI.Common.Extensions.Transformations;
using OI.Data.Contexts;
using OI.Data.Helpers;
using OI.Data.Model.Orders;
using OI.Data.Translators;
using OI.Glue.Models;
using OI.Glue.Repos;

namespace OI.Data.Repos.Orders;

internal class OrderRepo(OiServiceDbContext serviceDbContext) : BaseEfRepo<OiServiceDbContext,Order>(serviceDbContext), IOrderRepo
{
    /// <summary>
    /// gets an order from the persistence store
    /// </summary>
    /// <param name="orderId"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<IOrder?> GetOrderAsync(Guid orderId, CancellationToken token = default)
    {
        Order? result = await DbContext.Orders
            .Where(o => o.Id == orderId)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(token);

        return result.Translate();
    }

    /// <summary>
    /// gets the next available order number
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<int> GetNextOrderNumberAsync(CancellationToken cancellationToken = default)
    {
        OrderCounter counter = await DbContext.OrderCounters.FirstAsync(cancellationToken);
        int orderNumber = counter.NextOrderNumber;
        counter.NextOrderNumber++;
        counter.Modified = DateTime.UtcNow;
        DbContext.OrderCounters.Update(counter);
        await SaveAsync(cancellationToken);
        return orderNumber;
    }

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
                OrderItem newItem = CreateOrderItem(createOrderItemRequest, order.Id);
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

    /// <summary>
    /// gets a limited order view based on the criteria passed in
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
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
    /// <summary>
    /// gets the number of records in the system that meet the criteria passed in
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<long> GetOrdersCountAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null,CancellationToken cancellationToken = default)
    {
        IQueryable<Order> filtered = await DbContext.Orders.BuildFilterQueryAsync(filterCriteria!, cancellationToken);
        filtered = filtered.Where(o => o.CanceledDate == null);
        return await filtered.LongCountAsync(cancellationToken);
    }

    /// <summary>
    /// updates the order
    /// </summary>
    /// <param name="request"></param>
    /// <param name="userUpdating"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="RequiredObjectException"></exception>
    public async Task UpdateOrder(IUpdateOrder request, string userUpdating, CancellationToken cancellationToken = default)
    {
        Order? order = await DbContext.Orders
            .Where(o => o.Id == request.Id)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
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
            //List<OrderItem> orderItems = await this.DbContext.OrderItems
            //    .Where(oi => oi.OrderId == order.Id)
            //    .ToListAsync<OrderItem>(cancellationToken);
            order.OrderItems ??= [];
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

            foreach (OrderItem orderOrderItem in order.OrderItems!)
            {
                bool missing = request.OrderItems!.FirstOrDefault(o => o.ProductId == orderOrderItem.ProductId) == null;
                if (missing)
                {
                    order.OrderItems.Remove(orderOrderItem);
                }
            }

            await SaveAsync(cancellationToken);
        }
    }

    /// <summary>
    /// This sets the order into a canceled state.
    /// It is basically a soft delete
    /// </summary>
    /// <param name="id"></param>
    /// <param name="clientContextDisplayName"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    /// <exception cref="RequiredObjectException"></exception>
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

    /// <summary>
    /// gets a limited order view based on the criteria passed in of canceled orders
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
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

    /// <summary>
    /// gets the number of records in the system that meet the criteria passed in of canceled orders
    /// </summary>
    /// <param name="filterCriteria"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<long> GetCanceledOrdersCountAsync(Dictionary<string, IFilterMetaData[]>? filterCriteria = null,CancellationToken cancellationToken = default)
    {
        IQueryable<Order> filtered = await DbContext.Orders.BuildFilterQueryAsync(filterCriteria!, cancellationToken);
        filtered = filtered.Where(o => o.CanceledDate != null);
        return await filtered.LongCountAsync(cancellationToken);
    }

    /// <summary>
    /// Marks an order as completed.
    /// </summary>
    /// <param name="id">The unique identifier of the order.</param>
    /// <param name="completedDate">The date and time the order was completed.</param>
    /// <param name="completedByUserName">The name of the user who completed the order.</param>
    /// <param name="token">The token used to observe cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="RequiredObjectException">The order identified by <paramref name="id"/> does not exist.</exception>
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

    /// <summary>
    /// creates an order
    /// </summary>
    /// <param name="request"></param>
    /// <param name="orderId"></param>
    /// <returns></returns>
    private static OrderItem CreateOrderItem(ICreateOrderItem request, Guid orderId)
    {
        return new OrderItem()
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            OrderId = orderId,
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            Price = request.Price ?? decimal.Zero,
            Quantity = request.Quantity ?? 0,
            Total = request.Total ?? (request.Price ?? decimal.Zero) * (request.Quantity ?? 0),
            NonTaxable = request.NonTaxable,
            Created = DateTime.UtcNow
        };
    }
}
