namespace OI.Data.Model.Orders;

internal class OrderItemCharacteristic
{
    public Guid Id { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid ProductCharacteristicId { get; set; }
    public Guid ProductId { get; set; }
    public string Name { get; set; }
    public string Value { get; set; }
    public OrderItem Item { get; set; }

    public TResult Translate<TResult>()
    {
        throw new NotImplementedException();
    }
}