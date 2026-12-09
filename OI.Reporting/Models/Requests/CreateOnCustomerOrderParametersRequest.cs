using OI.Glue.Models.Orders;

namespace OI.Reporting.Models.Requests;

public record CreateOnCustomerOrderParametersRequest(
    DateTime? StartDate,
    DateTime? EndDate,
    Guid? CustomerId,
    OrderStatus OrderStatus = OrderStatus.None);