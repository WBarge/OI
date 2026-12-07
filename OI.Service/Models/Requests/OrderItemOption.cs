using OI.Glue.Models.Orders;

namespace OI.Service.Models.Requests;

/// <inheritdoc />
public class OrderItemOption :IOrderItemOption
{
    /// <inheritdoc />
    public Guid? Id { get; set; }

    /// <inheritdoc />
    public Guid OrderItemId { get; set; }

    /// <inheritdoc />
    public Guid ProductOptionId { get; set; }

    /// <inheritdoc />
    public Guid OptionId { get; set; }

    /// <inheritdoc />
    public Guid ProductId { get; set; }

    /// <inheritdoc />
    public string Name { get; set; }

    /// <inheritdoc />
    public decimal Price { get; set; }
}