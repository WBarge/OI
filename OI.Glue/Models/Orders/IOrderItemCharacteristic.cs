namespace OI.Glue.Models.Orders;

public  interface IOrderItemCharacteristic
{
    Guid? Id { get; set; }
    Guid OrderItemId { get; set; }
    Guid ProductCharacteristicId { get; set; }
    Guid ProductId { get; set; }
    string Name { get; set; }
    string Value { get; set; }
}