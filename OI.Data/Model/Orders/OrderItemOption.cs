namespace OI.Data.Model.Orders;

internal class OrderItemOption 
{
    public Guid Id { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid ProductOptionId { get; set; }
    public Guid OptionId { get; set; }
    public Guid ProductId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public OrderItem Item { get; set; }

}