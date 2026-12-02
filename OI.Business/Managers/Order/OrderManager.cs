using Microsoft.Extensions.Logging;
using OI.Common.Exceptions;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Order;
using OI.Glue.Models.Common;
using OI.Glue.Models.Orders;
using OI.Glue.Repos;
using OI.Glue.Security;

namespace OI.Business.Managers.Order;

/// <summary>
/// Manages order-related business logic.
/// </summary>
internal class OrderManager(IOrderRepo orderRepo, ICustomerRepo customerRepo, ILogger<OrderManager> logger,IClientContext clientContext) : IOrderManager
{
    private readonly IOrderRepo _orderRepo = orderRepo ?? throw new ArgumentNullException(nameof(orderRepo));
    private readonly ICustomerRepo _customerRepo = customerRepo ?? throw new ArgumentNullException(nameof(customerRepo));
    private readonly ILogger<OrderManager> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IClientContext _clientContext = clientContext ?? throw new ArgumentNullException(nameof(clientContext));

    internal const int DEFAULT_PAGE_SIZE = 100000;

    /// <summary>
    /// Creates an order in the system
    /// </summary>
    /// <param name="request">The order to create.  IF this is null then an empty order will be created and returned. An unknown customerId will be cleared</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="RequestException"></exception>
    public async Task<IOrder> CreateOrderAsync(ICreateOrder? request, CancellationToken cancellationToken = default)
    {
        request ??= new DefaultCreateOrder();
        _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);
        await ApplyCustomerDefaultAddressesAsync(request, cancellationToken);
        request.OrderDate ??= DateTime.UtcNow;
        request.Shipping ??= decimal.Zero;
        request.Tax ??= decimal.Zero;
        request.SubTotal ??= decimal.Zero;
        request.Total ??= decimal.Zero;
        if (request.OrderItems != null && request.OrderItems.Any())
        {
            decimal calculatedSubTotal = decimal.Zero;
            int itemNumber = 0;
            foreach (ICreateOrderItem createOrderItemRequest in request.OrderItems)
            {
                itemNumber++;
                if (createOrderItemRequest.ProductId.IsEmpty())
                {
                    throw new RequestException($"Order item {itemNumber} has no {nameof(ICreateOrderItem.ProductId)}. Every order item must reference a product.");
                }
                createOrderItemRequest.Price ??= decimal.Zero;
                createOrderItemRequest.Quantity ??= 0;
                createOrderItemRequest.Total ??= decimal.Zero;

                decimal? calculatedItemTotal = createOrderItemRequest.Price * createOrderItemRequest.Quantity;
                if (createOrderItemRequest.Total != calculatedItemTotal)
                {
                    _logger.LogInformation("Overriding OrderItem Total from {Requested} to calculated {Calculated}", createOrderItemRequest.Total, calculatedItemTotal);
                    createOrderItemRequest.Total = calculatedItemTotal;
                }
                calculatedSubTotal += calculatedItemTotal ?? decimal.Zero;
            }
            if (request.SubTotal != calculatedSubTotal)
            {
                _logger.LogInformation("Overriding SubTotal from {Requested} to calculated {Calculated}", request.SubTotal, calculatedSubTotal);
                request.SubTotal = calculatedSubTotal;
            }
        }
        decimal? calculatedTotal = request.SubTotal + request.Shipping + request.Tax;
        if (request.Total != calculatedTotal)
        {
            _logger.LogInformation("Overriding Total from {Requested} to calculated {Calculated}", request.Total, calculatedTotal);
            request.Total = calculatedTotal;
        }
        int orderNumber = await _orderRepo.GetNextOrderNumberAsync(cancellationToken);
        _logger.LogInformation("Assigned order number {OrderNumber}", orderNumber);
        const bool IS_PENDING = true;
        IOrder order = await _orderRepo.CreateOrderAsync(request, orderNumber, IS_PENDING, _clientContext.DisplayName, cancellationToken);
        _logger.LogInformation("Created order {OrderNumber}", order.OrderNumber);
        return order;
    }

    /// <summary>
    /// get a limited view of orders in the system based on the criteria passed in
    /// </summary>
    /// <param name="filters"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<PagedResult<IOrderSearch>> GetOrdersPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? page, int? pageSize, CancellationToken cancellationToken)
    {
        int pageNumber = page is null or < 1 ? 1 : page.Value;
        int size = pageSize is null or < 1 ? DEFAULT_PAGE_SIZE : pageSize.Value;
        _logger.LogInformation("Listing orders, page {Page} with page size {PageSize}", pageNumber, size);

        try
        {
            IEnumerable<IOrderSearch> data = await _orderRepo.FindPagedOrderRecordsAsync(filters, pageNumber, size, cancellationToken);
            long totalRecordSize = await _orderRepo.GetOrdersCountAsync(filters, cancellationToken);
            return new PagedResult<IOrderSearch>(data, totalRecordSize);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    /// <summary>
    /// get a limited view of orders in the system based on the criteria passed in of canceled orders
    /// </summary>
    /// <param name="filters"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<PagedResult<IOrderSearch>> GetCanceledOrdersPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? page, int? pageSize, CancellationToken cancellationToken)
    {
        int pageNumber = page is null or < 1 ? 1 : page.Value;
        int size = pageSize is null or < 1 ? DEFAULT_PAGE_SIZE : pageSize.Value;
        _logger.LogInformation("Listing orders, page {Page} with page size {PageSize}", pageNumber, size);

        // Run one after the other: both queries use the same DbContext, which cannot run two queries at once.
        IEnumerable<IOrderSearch> data =
            await _orderRepo.FindPagedCanceledOrderRecordsAsync(filters, pageNumber, size, cancellationToken);
        long totalRecordSize = await _orderRepo.GetCanceledOrdersCountAsync(filters, cancellationToken);
        return new PagedResult<IOrderSearch>(data, totalRecordSize);

    }

    /// <summary>
    /// Completes the order identified by the specified ID.
    /// </summary>
    /// <param name="id">The unique identifier of the order.</param>
    /// <param name="token">A token that can cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="RequiredObjectException">Thrown when id is empty.</exception>
    public async Task CompleteOrderAsync(Guid id, CancellationToken token = default)
    {
        if (id.IsEmpty())
        {
            throw new RequiredObjectException("The id of the order is required.");
        }
        await _orderRepo.CompleteOrderAsync(id,DateTime.UtcNow,_clientContext.DisplayName, token);
    }

    /// <summary>
    /// Updates the order in the system
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="RequiredObjectException"></exception>
    public async Task UpdateOrderAsync(IUpdateOrder request, CancellationToken cancellationToken)
    {
        if (request.IsEmpty() || request.Id.IsEmpty())
        {
            throw new RequiredObjectException();
        }

        IOrder? preexistingOrder = await _orderRepo.GetOrderAsync(request.Id, cancellationToken);
        if (preexistingOrder.IsEmpty())
        {
            throw new RequiredObjectException("The id is not a valid order id");
        }

#pragma warning disable CS8602 // Dereference of a possibly null reference.
        if (request.OrderDate.IsEmpty() && preexistingOrder.OrderDate.IsNotEmpty())
        {
            request.OrderDate = preexistingOrder.OrderDate;
        }

        if (request.OrderNumber == 0 && preexistingOrder.OrderNumber > -1)
        {
            request.OrderNumber = preexistingOrder.OrderNumber;
        }
#pragma warning restore CS8602 // Dereference of a possibly null reference.

        await _orderRepo.UpdateOrder(request, _clientContext.DisplayName, cancellationToken);
    }

    /// <summary>
    /// get the order for the passed in id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="token"></param>
    /// <returns>
    ///     Will return null if the order is not found
    /// </returns>
    public async Task<IOrder?> GetOrderByIdAsync(Guid id, CancellationToken token = default)
    {
        return await _orderRepo.GetOrderAsync(id, token);
    }

    /// <summary>
    /// This will mark the order as canceled
    /// </summary>
    /// <param name="id"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task CancelOrderAsync(Guid id, CancellationToken token)
    {
        await _orderRepo.SetCancelationDataForOrderAsync(id, _clientContext.DisplayName, token);
    }

    /// <summary>
    /// When the request names an existing customer, fills in the billing and/or shipping address from the customer's defaults.
    /// Each address is treated as a unit: it is only filled in when none of its fields were supplied on the request,
    /// so a partly supplied address is never mixed with the customer's default.
    /// </summary>
    private async Task ApplyCustomerDefaultAddressesAsync(ICreateOrder request, CancellationToken cancellationToken)
    {
        ICustomer? customer = await _customerRepo.GetCustomerByIdAsync(request.CustomerId, cancellationToken);
        if (customer == null)
        {
            _logger.LogError("Customer {CustomerId} was not found; using the addresses on the request as supplied", request.CustomerId);
            _logger.LogError("Setting the customer to empty");
            throw new RequiredObjectException("The customer was not found");
        }

        bool billingSupplied = HasAnyValue(request.BillingAddress1, request.BillingAddress2, request.BillingCity, request.BillingStateCode, request.BillingZipCode);
        bool customerHasBilling = HasAnyValue(customer.DefaultBillingAddress1, customer.DefaultBillingAddress2, customer.DefaultBillingCity, customer.DefaultBillingStateCode, customer.DefaultBillingZipCode);
        if (!billingSupplied && customerHasBilling)
        {
            request.BillingAddress1 = customer.DefaultBillingAddress1 ?? string.Empty;
            request.BillingAddress2 = customer.DefaultBillingAddress2 ?? string.Empty;
            request.BillingCity = customer.DefaultBillingCity ?? string.Empty;
            request.BillingStateCode = customer.DefaultBillingStateCode ?? string.Empty;
            request.BillingZipCode = customer.DefaultBillingZipCode ?? string.Empty;
            _logger.LogInformation("Populated the billing address from the defaults of customer {CustomerId}", request.CustomerId);
        }

        bool shippingSupplied = HasAnyValue(request.ShippingAddress1, request.ShippingAddress2, request.ShippingCity, request.ShippingStateCode, request.ShippingZipCode);
        bool customerHasShipping = HasAnyValue(customer.DefaultShippingAddress1, customer.DefaultShippingAddress2, customer.DefaultShippingCity, customer.DefaultShippingStateCode, customer.DefaultShippingZipCode);
        if (!shippingSupplied && customerHasShipping)
        {
            request.ShippingAddress1 = customer.DefaultShippingAddress1 ?? string.Empty;
            request.ShippingAddress2 = customer.DefaultShippingAddress2 ?? string.Empty;
            request.ShippingCity = customer.DefaultShippingCity ?? string.Empty;
            request.ShippingStateCode = customer.DefaultShippingStateCode ?? string.Empty;
            request.ShippingZipCode = customer.DefaultShippingZipCode ?? string.Empty;
            _logger.LogInformation("Populated the shipping address from the defaults of customer {CustomerId}", request.CustomerId);
        }
    }

    /// <summary>
    /// does any of the strings passed in have a value
    /// </summary>
    /// <param name="values"></param>
    /// <returns></returns>
    private static bool HasAnyValue(params string?[] values)
    {
        return values.Any(value => !string.IsNullOrWhiteSpace(value));
    }

    /// <summary>
    /// used by the CreateOrderAsync method for when the order parameter is null.
    /// </summary>
    private sealed class DefaultCreateOrder : ICreateOrder
    {
        public string? PoNumber { get; set; } = string.Empty;
        public string? Terms { get; set; }= string.Empty;
        public string? Via { get; set; }= string.Empty;
        public Guid CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? BillingAddress1 { get; set; } = string.Empty;
        public string? BillingAddress2 { get; set; } = string.Empty;
        public string? BillingCity { get; set; } = string.Empty;
        public string? BillingStateCode { get; set; } = string.Empty;
        public string? BillingZipCode { get; set; } = string.Empty;
        public string? ShippingAddress1 { get; set; } = string.Empty;
        public string? ShippingAddress2 { get; set; } = string.Empty;
        public string? ShippingCity { get; set; } = string.Empty;
        public string? ShippingStateCode { get; set; } = string.Empty;
        public string? ShippingZipCode { get; set; } = string.Empty;
        public decimal? SubTotal { get; set; }
        public decimal? Shipping { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Total { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public IEnumerable<ICreateOrderItem>? OrderItems { get; set; }
    }
}