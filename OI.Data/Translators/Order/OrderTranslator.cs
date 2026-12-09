using OI.Data.Translators.Internal_Models.Order;
using OI.Glue.Models.Orders;

namespace OI.Data.Translators.Order;

internal static class OrderTranslator
{
    public static IOrder? Translate(this Model.Orders.Order? order)
    {
        if (order == null)
        {
            return null;
        }
        Internal_Models.Order.Order temp = new()
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            CompletedDate = order.CompletedDate ?? null,
            CanceledDate = order.CanceledDate ?? null,
            CanceledBy = order.CanceledBy ?? null,
            PoNumber = order.PoNumber,  
            Terms = order.Terms,
            Via = order.Via,
            CustomerId = order.CustomerId,
            Customer = order.Customer?.Translate(),
            BillingAddress1 = order.BillingAddress1 ?? string.Empty,
            BillingAddress2 = order.BillingAddress2 ?? string.Empty,
            BillingCity = order.BillingCity ?? string.Empty,
            BillingStateCode = order.BillingStateCode ?? string.Empty,
            BillingZipCode = order.BillingZipCode ?? string.Empty,
            ShippingAddress1 = order.ShippingAddress1 ?? string.Empty,
            ShippingAddress2 = order.ShippingAddress2 ?? string.Empty,
            ShippingCity = order.ShippingCity ?? string.Empty,
            ShippingStateCode = order.ShippingStateCode ?? string.Empty,
            ShippingZipCode = order.ShippingZipCode ?? string.Empty,
            OrderItems = order.OrderItems?.Select(orderItem => orderItem.Translate()).ToList() ?? [],
            SubTotal = order.SubTotal,
            Shipping = order.Shipping,
            Tax = order.Tax,
            Total = order.Total,
            IsPending = order.IsPending,
            EstimateId = order.EstimateId,
            OrderId = order.OrderId,
            InvoiceId = order.InvoiceId,
            Notes = order.Notes,
            CreatedBy = order.CreatedBy,
            Status = order.CalculateOrderStatus()
        };

        return temp;
    }

    public static IQueryable<OrderSearch> ToSearchResult(this IQueryable<Model.Orders.Order> orders)
    {
        //the last name and phone number are required in the system but the code is to get the complier and IDE to shut up
        return
            orders.Select(c => new OrderSearch
        {
            Id = c.Id,
            OrderNumber = c.OrderNumber,
            CustomerName = (c.Customer != null ? c.Customer.FirstName+ " " : string.Empty)  + (c.Customer != null ? c.Customer.LastName : string.Empty),
            PhoneNumber = c.Customer != null ? c.Customer.PhoneNumber : string.Empty,
            OrderDate = c.OrderDate,
            CompletedDate = c.CompletedDate,
            Total = c.Total,
            IsPending = c.IsPending,
            Status = c.CalculateOrderStatus()
            });
    }

}