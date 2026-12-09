using OI.Data.Model.Orders;
using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Order;

internal static class OrderItemTranslator
{
    public static IOrderItem Translate(this OrderItem orderItem)
    {
        return new Internal_Models.Order.OrderItem
        {
            Id = orderItem.Id,
            ProductId = orderItem.ProductId,
            Name = orderItem.Name,
            Description = orderItem.Description,
            Sku = orderItem.Sku,
            Price = orderItem.Price,
            Cost = orderItem.Cost,
            Quantity = orderItem.Quantity,
            Total = orderItem.Total,
            Options = orderItem.Options?.Select(orderItemOption => orderItemOption.Translate()).ToList() ?? [],
            Characteristics = orderItem.Characteristics?.Select(charact=> charact.Translate()).ToList() ?? []
        };
    }

    public static IOrderItemOption Translate(this OrderItemOption option)
    {
        return new OI.Data.Translators.Internal_Models.Order.OrderItemOption()
        {
            Id = option.Id,
            OrderItemId = option.OrderItemId,
            ProductOptionId = option.ProductOptionId,
            OptionId = option.OptionId,
            ProductId = option.ProductId,
            Name = option.Name,
            Price = option.Price
        };
    }

    public static IOrderItemCharacteristic Translate(this OrderItemCharacteristic characteristic)
    {
        return new OI.Data.Translators.Internal_Models.Order.OrderItemCharacteristic()
        {
            Id = characteristic.Id,
            OrderItemId = characteristic.OrderItemId,
            ProductCharacteristicId = characteristic.ProductCharacteristicId,
            ProductId = characteristic.ProductId,
            Name = characteristic.Name,
            Value = characteristic.Value
        };
    }

}