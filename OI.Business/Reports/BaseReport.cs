using Microsoft.Extensions.Logging;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace OI.Business.Reports;

/// <summary>
/// Provides the base implementation for generating reports as PDF documents.
/// All reports should inherit from this class and implement the abstract methods to build the data model and report document.
/// Any parameter needed should be a property on the report class
/// The parameters are set via property injection in the ReportFactory
/// It is important that the parameters are serializable and deserializable so that the report can be generated in a background process
/// and the entry point for the report should pass in the parameters as name value pairs to the report Orchestrator.
/// </summary>
public abstract class BaseReport()
{
    public Guid GenerationId { get; }
    private readonly ILogger _logger;
    protected BaseReport(Guid id, ILogger logger) : this()
    {
        id.Required(nameof(id));//enforce the id used to identify the report
        GenerationId = id;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // The name of the report, used for logging and identification purposes
    public abstract string ReportName { get; }

    /// <summary>
    /// Generates the report and returns it as a PDF byte array.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token used to cancel report generation.</param>
    /// <returns>A task whose result contains the generated PDF document as a byte array.</returns>
    public async Task<byte[]> GenerateReportAsync(CancellationToken cancellationToken = default)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        CancellationToken = cancellationToken;
        
        await BuildDataModelAsync();
        IDocument generatedReport = await BuildReportDocumentAsync();
        byte[] reportBytes;

        try
        {
            reportBytes = generatedReport.GeneratePdf();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report document for {ReportName} with GenerationId: {GenerationId}", ReportName, GenerationId);
            throw;
        }

        return reportBytes;
    }

    /// <summary>
    /// Gets or sets the token used to observe cancellation requests.
    /// </summary>
    protected CancellationToken CancellationToken { get; set; }
    
    /// <summary>
    /// Gets a value indicating whether cancellation has been requested.
    /// </summary>
    protected bool ShouldStop{ get{ return CancellationToken.IsCancellationRequested; }}

    /// <summary>
    /// Builds the report data model asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous build operation.</returns>
    protected abstract Task BuildDataModelAsync();

    /// <summary>
    /// Builds the report document asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the report document.</returns>
    protected abstract Task<IDocument> BuildReportDocumentAsync();
    
}