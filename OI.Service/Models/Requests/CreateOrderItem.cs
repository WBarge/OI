using OI.Glue.Models.Orders;

namespace OI.Service.Models.Requests;

/// <summary>Represents a request to create an order item.</summary>
public class CreateOrderItem : ICreateOrderItem
{
    /// <inheritdoc/>
    public Guid? Id { get; set; }
    /// <inheritdoc/>
    public Guid ProductId { get; set; }
    /// <inheritdoc/>
    public string Name { get; set; } = string.Empty;
    /// <inheritdoc/>
    public string Description { get; set; } = string.Empty;
    /// <inheritdoc/>
    public string Sku { get; set; } = string.Empty;
    /// <inheritdoc/>
    public decimal? Price { get; set; }
    /// <inheritdoc/>
    public decimal? Cost { get; set; }
    /// <inheritdoc/>
    public int? Quantity { get; set; }
    /// <inheritdoc/>
    public decimal? Total { get; set; }
    /// <inheritdoc/>
    public bool NonTaxable { get; set; }

    /// <summary>
    /// Gets or sets the options associated with the order item.
    /// </summary>
    public IEnumerable<OrderItemOption>? Options { get; set; }

    /// <summary>
    /// Gets or sets the options for the order item.
    /// </summary>
    IEnumerable<IOrderItemOption>? ICreateOrderItem.Options
    {
        get => Options;
        set => Options = value?.Select(ToCreateOrderItemOption).ToList();
    }

    /// <summary>
    /// Creates an order item option from the specified option.
    /// </summary>
    /// <param name="option">The option to convert.</param>
    /// <returns>The existing <see cref="OrderItemOption"/> if <paramref name="option"/> is already that type; otherwise, a new
    /// instance with the option's values.</returns>
    private OrderItemOption ToCreateOrderItemOption(IOrderItemOption option)
    {
        return option as OrderItemOption ?? new OrderItemOption
        {
            OrderItemId = option.OrderItemId,
            ProductOptionId = option.ProductOptionId,
            OptionId = option.OptionId,
            ProductId = option.ProductId,
            Name = option.Name,
            Price = option.Price
        };
    }

    /// <summary>
    /// Gets or sets the characteristics associated with the order item.
    /// </summary>
    public IEnumerable<OrderItemCharacteristic>? Characteristics { get; set; }

    /// <summary>
    /// Gets or sets the characteristics of the order item.
    /// </summary>
    IEnumerable<IOrderItemCharacteristic>? ICreateOrderItem.Characteristics
    {
        get => Characteristics;
        set => Characteristics = value?.Select(ToOrderItemCharacteristic).ToList();
    }

    /// <summary>
    /// Converts an order item characteristic to an <see cref="OrderItemCharacteristic"/>.
    /// </summary>
    /// <param name="characteristic">The characteristic to convert.</param>
    /// <returns>The existing <see cref="OrderItemCharacteristic"/> instance, or a new instance populated from the specified
    /// characteristic.</returns>
    private static OrderItemCharacteristic ToOrderItemCharacteristic(IOrderItemCharacteristic characteristic)
    {
        return characteristic as OrderItemCharacteristic ?? new OrderItemCharacteristic
        {
            OrderItemId = characteristic.OrderItemId,
            ProductCharacteristicId = characteristic.ProductCharacteristicId,
            ProductId = characteristic.ProductId,
            Name = characteristic.Name,
            Value = characteristic.Value
        };
    }
}
