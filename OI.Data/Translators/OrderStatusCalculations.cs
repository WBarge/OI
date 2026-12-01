using OI.Data.Model.Orders;
using OI.Glue.Models;

namespace OI.Data.Translators;

internal static class OrderStatusCalculations
{
    internal static OrderStatus CalculateOrderStatus(this Order order)
    {
        OrderStatus returnValue = OrderStatus.None;
        if (order.CanceledDate.HasValue)
        {
            returnValue = OrderStatus.Canceled;
        }
        else if (order.EstimateId == null)
        {
            returnValue = OrderStatus.Quoted;
        }
        else if (order is { EstimateId: not null, OrderId: null })
        {
            returnValue = OrderStatus.Estimated;
        }
        else if (order is { EstimateId: not null, OrderId: not null, CompletedDate: null })
        {
            returnValue = OrderStatus.Ordered;
        }
        else if (order is { EstimateId: not null, OrderId: not null, CompletedDate: not null, InvoiceId: null })
        {
            returnValue = OrderStatus.Completed;
        }
        else if (order is { EstimateId: not null, OrderId: not null, CompletedDate: not null, InvoiceId: not null })
        {
            returnValue = OrderStatus.Invoiced;
        }
        return returnValue;
    }
}