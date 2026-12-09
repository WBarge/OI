using Microsoft.Extensions.Logging;
using OI.Business.Reports.User.SalesByUserReport;
using OI.Business.Reports.User.UserOrderBreakDownReport;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Reporting;
using OI.Glue.Models.Orders;

namespace OI.Business.Managers.Reporting;

internal class UserReportManager(ILogger<UserReportManager> logger, IReportOrchestrator reportOrchestrator) : IUserReportManager
{
    private readonly ILogger<UserReportManager> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IReportOrchestrator _reportOrchestrator = reportOrchestrator ?? throw new ArgumentNullException(nameof(reportOrchestrator));


    public async Task CreateSalesByUser(Guid reportId,
        string userName,
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));

        string reportingName = "Sales By User report";

        _logger.LogInformation("Starting {reportingName} generation , ReportId: {ReportId}, User: {UserName}", reportingName, reportId, userName);
        (string Name, object? Value)[] reportParameters =
        [
            ("StartDate", startDate),
            ("EndDate", endDate),
            ("OrderStatus", orderStatus)
        ];
        await _reportOrchestrator.CreateAndSaveReport<SalesByUser>(reportId, reportingName, userName, userId, token, reportParameters);

        _logger.LogInformation("Successfully generated and saved {reportingName} for ReportId: {ReportId}", reportingName, reportId);
    }

    public async Task CreateUserOrderBreakDown(Guid reportId,
        string userName,
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));

        string reportingName = "User Order Break Down report";

        _logger.LogInformation("Starting {reportingName} generation , ReportId: {ReportId}, User: {UserName}", reportingName, reportId, userName);
        (string Name, object? Value)[] reportParameters =
        [
            ("StartDate", startDate),
            ("EndDate", endDate),
            ("OrderStatus", orderStatus)
        ];
        await _reportOrchestrator.CreateAndSaveReport<UserOrderBreakDown>(reportId, reportingName, userName, userId, token, reportParameters);

        _logger.LogInformation("Successfully generated and saved {reportingName} for ReportId: {ReportId}", reportingName, reportId);
    }
}