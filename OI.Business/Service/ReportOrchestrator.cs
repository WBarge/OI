using Microsoft.Extensions.Logging;
using OI.Business.Reports;
using OI.Glue.Notifications;
using OI.Glue.Repos;

namespace OI.Business.Service;

/// <summary>
/// Coordinates report creation, persistence, and user notifications.
/// </summary>
/// <param name="logger">The logger used to record report generation failures and notification warnings.</param>
/// <param name="reportFactory">The factory used to create report instances.</param>
/// <param name="jobResultRepo">The repository used to store report job placeholders and generated results.</param>
/// <param name="notificationPublisher">The publisher used to notify users of report generation outcomes.</param>
internal class ReportOrchestrator(ILogger<ReportOrchestrator> logger, IReportFactory reportFactory, IJobResultRepo jobResultRepo,INotificationPublisher notificationPublisher) : IReportOrchestrator
{
    private readonly ILogger<ReportOrchestrator> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IReportFactory _reportFactory = reportFactory ?? throw new ArgumentNullException(nameof(reportFactory));
    private readonly IJobResultRepo _jobResultRepo = jobResultRepo ?? throw new ArgumentNullException(nameof(jobResultRepo));
    private readonly INotificationPublisher _notificationPublisher = notificationPublisher ?? throw new ArgumentNullException(nameof(notificationPublisher));

    private const string SUCCESS_MESSAGE_TYPE = "Success";
    private const string ERROR_MESSAGE_TYPE = "Error";
    private const string MESSAGE_TITLE = "Generated";

    /// <summary>
    ///  Creates and saves the report in the DB
    /// </summary>
    /// <typeparam name="TReportType"></typeparam>
    /// <param name="reportId">an id to uniquely id the report</param>
    /// <param name="reportingName">the name of the report that will show as a job result name</param>
    /// <param name="userName"></param>
    /// <param name="userId"></param>
    /// <param name="token"></param>
    /// <param name="properties">the properties needed to generate the report done via property injection</param>
    /// <returns></returns>
    public async Task CreateAndSaveReport<TReportType>( Guid reportId,
                                                        string reportingName,
                                                        string userName, 
                                                        string userId,
                                                        CancellationToken token,
                                                        params (string Name, object? Value)[] properties
        ) where TReportType : BaseReport
    {
        string reportName = string.Empty;
        try
        {
            //This is an async process so we want to create a job record in case the user tries to get the report before its finished
            await _jobResultRepo.CreateJobResultPlaceholderAsync(reportId, reportingName,userName, true, token);
            
            BaseReport report = _reportFactory.GetReport<TReportType>(reportId,properties );
            reportName = report.ReportName;
            byte[] reportResult = await report.GenerateReportAsync(token);

            await _jobResultRepo.SaveJobResultAsync(reportId, report.ReportName, reportResult, token);

            await NotifyUserOfReportGeneration(userName, userId, reportName, reportId, token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate order report for ReportId: {ReportId}", reportId);
            await NotifyUserOfReportingError(userName, userId, reportName, reportId, token);
            throw;
        }
    }
    
    /// <summary>
    /// Notifies a user about an error that occurred during the generation of a report.
    /// </summary>
    /// <param name="userName">The name of the user who initiated the report generation.</param>
    /// <param name="userId">The unique identifier of the user who initiated the report generation.</param>
    /// <param name="reportName">The name of the report that failed to generate.</param>
    /// <param name="reportId">The id of the report, so the browser knows which report failed.</param>
    /// <param name="token">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    protected async Task NotifyUserOfReportingError(string userName, string userId, string reportName, Guid reportId, CancellationToken token)
    {
        string title = $"{reportName} {ERROR_MESSAGE_TYPE}";
        string message = $"{reportName} failed to generate by User: {userName}. Contact support or your administrator for assistance.";

        await _notificationPublisher.PublishEventAsync(NotificationTarget.User(userId), ERROR_MESSAGE_TYPE, title, message,
            NotificationEvents.REPORT_FAILED, reportId.ToString(), token);
    }

    /// <summary>
    /// Notifies a user about the successful generation of a report.
    /// </summary>
    /// <param name="userName">The name of the user who generated the report.</param>
    /// <param name="userId">The unique identifier of the user to be notified.</param>
    /// <param name="reportName">The name of the generated report.</param>
    /// <param name="reportId">The id of the report, so the browser knows which report is ready to download.</param>
    /// <param name="token">A cancellation token to observe while waiting for the task to complete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    protected async Task NotifyUserOfReportGeneration(string userName, string userId, string reportName, Guid reportId, CancellationToken token)
    {
        string title = $"{reportName} {MESSAGE_TITLE}";
        string message = $"{reportName} was generated successfully by User: {userName}";
            
        bool accepted = await _notificationPublisher.PublishEventAsync(NotificationTarget.User(userId), SUCCESS_MESSAGE_TYPE, title, message,
            NotificationEvents.REPORT_READY, reportId.ToString(), token);

        if (!accepted)
        {
            _logger.LogWarning("The hub did not accept the test notification for user {UserId}", userId);
        }
    }

}