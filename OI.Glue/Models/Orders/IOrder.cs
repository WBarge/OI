namespace OI.Glue.Models.Orders;

public interface IOrder
{
    /// <summary>
    /// Gets or sets the identifier. Primary key for the order.
    /// </summary>
    Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the order number. A sequential number assigned to the order.
    /// </summary>
    int OrderNumber { get; set; }

    /// <summary>
    /// Gets or sets the order date. The date when the order was placed.
    /// </summary>
    DateTime OrderDate { get; set; }

    /// <summary>
    /// Gets or sets the completed date. The date when the order was completed or fulfilled.
    /// </summary>
    DateTime? CompletedDate { get; set; }
    
    /// <summary>
    /// The date the order was canceled
    /// </summary>
    public DateTime? CanceledDate { get; set; }

    /// <summary>
    /// Who was the user that submitted the cancelation of the order.
    /// </summary>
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


    /// <summary>
    /// Gets or sets the customer identifier. Foreign key to the customer who placed the order.
    /// </summary>
    Guid? CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the customer. The customer who placed the order.
    /// </summary>
    ICustomer? Customer { get; set; }

    /// <summary>
    /// Gets or sets the billing address line 1. The first line of the billing address for the order.
    /// </summary>
    string BillingAddress1 { get; set; }

    /// <summary>
    /// Gets or sets the billing address line 2. The second line of the billing address for the order.
    /// </summary>
    string BillingAddress2 { get; set; }

    /// <summary>
    /// Gets or sets the billing city. The city of the billing address for the order.
    /// </summary>
    string BillingCity { get; set; }

    /// <summary>
    /// Gets or sets the billing state code. The state code of the billing address for the order.
    /// </summary>
    string BillingStateCode { get; set; }

    /// <summary>
    /// Gets or sets the billing zip code. The zip code of the billing address for the order.
    /// </summary>
    string BillingZipCode { get; set; }

    /// <summary>
    /// Gets or sets the shipping address line 1. The first line of the shipping address for the order.
    /// </summary>
    string ShippingAddress1 { get; set; }

    /// <summary>
    /// Gets or sets the shipping address line 2. The second line of the shipping address for the order.
    /// </summary>
    string ShippingAddress2 { get; set; }

    /// <summary>
    /// Gets or sets the shipping city. The city of the shipping address for the order.
    /// </summary>
    string ShippingCity { get; set; }

    /// <summary>
    /// Gets or sets the shipping state code. The state code of the shipping address for the order.
    /// </summary>
    string ShippingStateCode { get; set; }

    /// <summary>
    /// Gets or sets the shipping zip code. The zip code of the shipping address for the order.
    /// </summary>
    string ShippingZipCode { get; set; }

    /// <summary>
    /// Gets or sets the order items. The collection of items included in the order.
    /// </summary>
    IEnumerable<IOrderItem> OrderItems { get; set; }

    /// <summary>
    /// Gets or sets the subtotal amount. The total cost of the order items before shipping and taxes.
    /// </summary>
    decimal SubTotal { get; set; }

    /// <summary>
    /// Gets or sets the shipping amount. The cost of shipping for the order.
    /// </summary>
    decimal Shipping { get; set; }

    /// <summary>
    /// Gets or sets the tax amount. The total tax applied to the order.
    /// </summary>
    decimal Tax { get; set; }

    /// <summary>
    /// Gets or sets the total amount. The final total cost of the order, including items, shipping, and taxes.
    /// </summary>
    decimal Total { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the order is pending. True when the order has been created but not yet processed.
    /// </summary>
    bool IsPending { get; set; }

    /// <summary>
    /// The report ID of the estimate associated with this order. These IDs link the order to its corresponding documents in the system.
    /// </summary>
    Guid? EstimateId { get; set; }

    /// <summary>
    /// The report ID of the order. This ID links the order to its corresponding document in the system.
    /// </summary>
    Guid? OrderId { get; set; }

    /// <summary>
    /// The report ID of the invoice associated with the order. This ID links the order to its corresponding invoice document in the system.
    /// </summary>
    Guid? InvoiceId { get; set; }

    /// <summary>
    /// Gets the current status of the order.
    /// </summary>
    OrderStatus Status { get; }

    /// <summary>
    /// Gets or sets any notes associated with the order.
    /// </summary>
    string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the name or identifier of the user who created the order.
    /// </summary>
    string CreatedBy { get; set; }
}