using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Internal_Models.Order;

public class OrderItemCharacteristic:IOrderItemCharacteristic
{
    public Guid? Id { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid ProductCharacteristicId { get; set; }
    public Guid ProductId { get; set; }
    public string Name { get; set; }
    public string Value { get; set; }
}