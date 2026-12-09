namespace OI.Glue.Models.Orders;

public interface ICreateOrderItem
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    Guid? Id { get; set; }
    /// <summary>
    /// Gets or sets the product identifier.
    /// </summary>
    Guid ProductId { get; set; }

    /// <summary>
    /// Gets or sets the name of the order item.
    /// </summary>
    string Name { get; set; }
    /// <summary>
    /// Gets or sets the description of the order item.
    /// </summary>
    string Description { get; set; }
    /// <summary>
    /// Gets or sets the SKU of the order item.
    /// </summary>
    string Sku { get; set; }
    /// <summary>
    /// Gets or sets the unit price of the order item.
    /// </summary>
    decimal? Price { get; set; }
    /// <summary>
    /// Gets or sets the cost. We want this in the order so we know the cost at the time of the order creation
    /// </summary>
    decimal? Cost { get; set; }
    /// <summary>
    /// Gets or sets the quantity of the order item.
    /// </summary>
    int? Quantity { get; set; }
    /// <summary>
    /// Gets or sets the total price of the order item (Price * Quantity). This value is calculated and overridden if it does not match the calculated value.
    /// </summary>
    decimal? Total { get; set; }
    /// <summary>
    /// Gets or sets a value indicating whether the item is not subject to tax.
    /// </summary>
    bool NonTaxable { get; set; }
    /// <summary>
    /// Gets or sets the options associated with the order item.
    /// </summary>
    IEnumerable<IOrderItemOption>? Options { get; set; }
    /// <summary>
    /// Gets or sets the characteristics associated with the order item.
    /// </summary>
    IEnumerable<IOrderItemCharacteristic>? Characteristics { get; set; }

}
