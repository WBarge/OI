using OI.Glue.Models.Orders;

namespace OI.Service.Models.Requests;

/// <inheritdoc />
public class OrderItemCharacteristic:IOrderItemCharacteristic
{
    /// <inheritdoc />
    public Guid? Id { get; set; }

    /// <inheritdoc />
    public Guid OrderItemId { get; set; }

    /// <inheritdoc />
    public Guid ProductCharacteristicId { get; set; }

    /// <inheritdoc />
    public Guid ProductId { get; set; }

    /// <inheritdoc />
    public string Name { get; set; }

    /// <inheritdoc />
    public string Value { get; set; }
}