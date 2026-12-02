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
            Quantity = orderItem.Quantity,
            Total = orderItem.Total
        };
    }
}