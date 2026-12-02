using OI.Business.Reports;

namespace OI.Business.Service;

//exception to general rule of having interfaces living in the glue project.
//This is a business service that is used by the orchestrator to get an instance of the report 
internal interface IReportFactory
{
    /// <summary>
    /// Creates a report instance based on the specified report type and parameters.
    /// </summary>
    /// <param name="generationId">
    /// The unique identifier for the report generation.
    /// </param>
    /// <param name="properties">
    /// An array of name-value pairs representing additional properties to apply to the report.
    /// </param>
    /// <returns>
    /// An instance of a class derived from <see cref="BaseReport"/> corresponding to the specified report type.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when a property name in <paramref name="properties"/> is empty.
    /// </exception>
    BaseReport GetReport<TReportType>(Guid reportId,params (string Name, object? Value)[] properties)where TReportType : BaseReport;
}