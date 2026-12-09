using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Internal_Models.Order;

internal class OrderItem : IOrderItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public int Quantity { get; set; }
    public decimal Total { get; set; }
    public IEnumerable<IOrderItemOption> Options { get; set; }
    public IEnumerable<IOrderItemCharacteristic> Characteristics { get; set; }
    public Guid ProductId { get; set; }
}