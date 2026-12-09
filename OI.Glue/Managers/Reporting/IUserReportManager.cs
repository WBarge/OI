using OI.Glue.Models.Orders;

namespace OI.Glue.Managers.Reporting;

public interface IUserReportManager
{
    Task CreateSalesByUser(Guid reportId,
        string userName,
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default);

    Task CreateUserOrderBreakDown(Guid reportId,
        string userName,
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default);
}