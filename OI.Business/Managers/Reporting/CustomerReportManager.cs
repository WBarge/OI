using Microsoft.Extensions.Logging;
using OI.Business.Reports.Customer.CustomerListReport;
using OI.Business.Reports.Customer.CustomerOrderListReport;
using OI.Business.Reports.Customer.CustomerProfitabilityReport;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Reporting;
using OI.Glue.Models.Orders;

namespace OI.Business.Managers.Reporting;

/// <summary>
/// This is the entry point for reports that are customer-centric.
/// </summary>
/// <param name="logger">The logger used to record report-generation activity.</param>
/// <param name="orchestrator">The report orchestrator used to create and save reports.</param>
internal class CustomerReportManager(ILogger<CustomerReportManager> logger, IReportOrchestrator orchestrator): ICustomerReportManager
{
    private readonly ILogger<CustomerReportManager> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IReportOrchestrator _orchestrator = orchestrator ?? throw new ArgumentNullException(nameof(orchestrator));

    /// <inheritdoc cref="ICustomerReportManager.CreateCustomerList"/>
    public async Task CreateCustomerList(Guid reportId, string userName, string userId, CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));


        _logger.LogInformation(
            "Starting Customer List report generation , ReportId: {ReportId}, User: {UserName}", reportId, userName);

        await _orchestrator.CreateAndSaveReport<CustomerList>(reportId, $"Customer List", userName, userId, token, []);

        _logger.LogInformation("Successfully generated and saved Customer List report for ReportId: {ReportId}", reportId);

    }

    /// <inheritdoc cref="ICustomerReportManager.CreateCustomerOrderList"/>
    public async Task CreateCustomerOrderList(Guid reportId, 
                                              string userName, 
                                              string userId,
                                              DateTime? startDate,
                                              DateTime? endDate,
                                              Guid? customerId,
                                              OrderStatus orderStatus = OrderStatus.None,
                                              CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));


        _logger.LogInformation("Starting Customer Order List report generation , ReportId: {ReportId}, User: {UserName}", reportId, userName);
        (string Name, object? Value)[] reportParameters =
        [
            ("StartDate", startDate),
            ("EndDate", endDate),
            ("CustomerId", customerId),
            ("OrderStatus", orderStatus)
        ];
        await _orchestrator.CreateAndSaveReport<CustomerOrderList>(reportId, $"Orders by Customer List Report", userName, userId, token, reportParameters);

        _logger.LogInformation("Successfully generated and saved Customer Order List report for ReportId: {ReportId}", reportId);

    }

    /// <inheritdoc cref="ICustomerReportManager.CreateCustomerProfitability"/>
    public async Task CreateCustomerProfitability(Guid reportId, 
        string userName, 
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        Guid? customerId,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));


        _logger.LogInformation("Starting Customer Profitability report generation , ReportId: {ReportId}, User: {UserName}", reportId, userName);
        (string Name, object? Value)[] reportParameters =
        [
            ("StartDate", startDate),
            ("EndDate", endDate),
            ("CustomerId", customerId),
            ("OrderStatus", orderStatus)
        ];
        await _orchestrator.CreateAndSaveReport<CustomerProfitability>(reportId, $"Customer Profitability Report", userName, userId, token, reportParameters);

        _logger.LogInformation("Successfully generated and saved Customer Profitability report for ReportId: {ReportId}", reportId);

    }

    
}