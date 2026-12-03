using Microsoft.Extensions.Logging;
using OI.Business.Reports.Customer.CustomerListReport;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Reporting;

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

    /// <summary>
    /// Creates and saves a Customer List report.
    /// </summary>
    /// <param name="reportId">The identifier of the report to create.</param>
    /// <param name="userName">The name of the user requesting the report.</param>
    /// <param name="userId">The identifier of the user requesting the report.</param>
    /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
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

    
}