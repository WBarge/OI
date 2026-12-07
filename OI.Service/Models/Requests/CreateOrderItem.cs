using OI.Glue.Models.Orders;

namespace OI.Service.Models.Requests;

/// <summary>Represents a request to create an order item.</summary>
public class CreateOrderItem : ICreateOrderItem
{
    /// <summary>
    /// The id of the order item
    /// </summary>
    public Guid? Id { get; set; }

    /// <summary>Gets or sets the product identifier.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the name of the order item.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Gets or sets the description of the order item.</summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>Gets or sets the SKU of the order item.</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Gets or sets the unit price of the order item.</summary>
    public decimal? Price { get; set; }
    /// <summary>Gets or sets the quantity of the order item.</summary>
    public int? Quantity { get; set; }
    /// <summary>
    /// Gets or sets the total price of the order item (Price * Quantity). This value is calculated and overridden if it does not match the calculated value.
    /// </summary>
    public decimal? Total { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is exempt from taxation.
    /// </summary>
    public bool NonTaxable { get; set; }

    /// <summary>
    /// Gets or sets the options associated with the order item.
    /// </summary>
    public IEnumerable<OrderItemOption>? Options { get; set; }

    IEnumerable<IOrderItemOption>? ICreateOrderItem.Options
    {
        get => Options;
        set => Options = value?.Select(ToCreateOrderItemOption).ToList();
    }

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

    IEnumerable<IOrderItemCharacteristic>? ICreateOrderItem.Characteristics
    {
        get => Characteristics;
        set => Characteristics = value?.Select(ToOrderItemCharacteristic).ToList();
    }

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
