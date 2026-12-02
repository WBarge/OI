using OI.Business.Reports;

namespace OI.Business.Service;

//exception to general rule of having interfaces living in the glue project.
//This is a business service that is used by the managers to orchestrate the report generation and saving of the results
//aka keep the business logic out of the managers and in a service that can be used by other managers if needed
internal interface IReportOrchestrator
{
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
    Task CreateAndSaveReport<TReportType>(Guid reportId,string reportingName,string userName, string userId,CancellationToken token,params (string Name, object? Value)[] properties) where TReportType : BaseReport;
}