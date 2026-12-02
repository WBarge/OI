namespace OI.Glue.Managers.Reporting;

public interface ICustomerReportManager
{
    /// <summary>
    /// Creates and saves a Customer List report.
    /// </summary>
    /// <param name="reportId">The identifier of the report to create.</param>
    /// <param name="userName">The name of the user requesting the report.</param>
    /// <param name="userId">The identifier of the user requesting the report.</param>
    /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task CreateCustomerList(Guid reportId, string userName, string userId, CancellationToken token = default);
}