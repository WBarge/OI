using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Internal_Models.Order;

internal class Order : IOrder
{
    public Guid Id { get; set; }
    public int OrderNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public DateTime? CanceledDate { get; set; }
    public string? CanceledBy { get; set; }

    /// <summary>
    /// Gets or sets the purchase order number associated with the order.
    /// This number is typically provided by the customer for tracking purposes.
    /// </summary>
    public string? PoNumber { get; set; }
    
    /// <summary>
    /// Gets or sets the payment terms associated with the order. 
    /// </summary>
    public string? Terms { get; set; }
    
    /// <summary>
    /// Gets or sets the method which the order was shipped.
    /// </summary>
    public string? Via { get; set; }
    public Guid? CustomerId { get; set; }
    public ICustomer? Customer { get; set; }
    public string BillingAddress1 { get; set; } = string.Empty;
    public string BillingAddress2 { get; set; } = string.Empty;
    public string BillingCity { get; set; } = string.Empty;
    public string BillingStateCode { get; set; } = string.Empty;
    public string BillingZipCode { get; set; } = string.Empty;
    public string ShippingAddress1 { get; set; } = string.Empty;
    public string ShippingAddress2 { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string ShippingStateCode { get; set; } = string.Empty;
    public string ShippingZipCode { get; set; } = string.Empty;
    public IEnumerable<IOrderItem> OrderItems { get; set; } = [];
    public decimal SubTotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public bool IsPending { get; set; }
    public Guid? EstimateId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? InvoiceId { get; set; }

    public OrderStatus Status { get; internal set; }
    public string? Notes { get; set; }
    public string CreatedBy { get; set; }
}
