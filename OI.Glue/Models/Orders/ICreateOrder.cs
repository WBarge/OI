namespace OI.Glue.Models.Orders;

public interface ICreateOrder
{
    public string? PoNumber { get; set; }
    public string? Terms { get; set; }
    public string? Via { get; set; }
    Guid CustomerId { get; set; }
    DateTime? OrderDate { get; set; }
    string? BillingAddress1 { get; set; }
    string? BillingAddress2 { get; set; }
    string? BillingCity { get; set; }
    string? BillingStateCode { get; set; }
    string? BillingZipCode { get; set; }
    string? ShippingAddress1 { get; set; }
    string? ShippingAddress2 { get; set; }
    string? ShippingCity { get; set; }
    string? ShippingStateCode { get; set; }
    string? ShippingZipCode { get; set; }
    decimal? SubTotal { get; set; }
    decimal? Shipping { get; set; }
    decimal? Tax { get; set; }
    decimal? Total { get; set; }
    string? Notes { get; set; }
    IEnumerable<ICreateOrderItem>? OrderItems { get; set; }
}
