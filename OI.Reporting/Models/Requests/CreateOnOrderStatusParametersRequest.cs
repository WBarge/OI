using OI.Glue.Models.Orders;

namespace OI.Reporting.Models.Requests;

public record CreateOnOrderStatusParametersRequest(    
    DateTime? StartDate,
    DateTime? EndDate,
    OrderStatus OrderStatus = OrderStatus.None);
