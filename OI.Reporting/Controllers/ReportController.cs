using Microsoft.AspNetCore.Mvc;
using OI.Glue.Managers.Reporting;
using OI.Glue.Models.Common;
using OI.Glue.Models.Jobs;
using OI.Reporting.Models.Requests;
using OI.Reporting.Transformers;

namespace OI.Reporting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController(ILogger<ReportController> logger,IReportResultManager reportResultManager) : ControllerBase
    {
        private readonly ILogger<ReportController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IReportResultManager _reportResultManager = reportResultManager ?? throw new ArgumentNullException(nameof(reportResultManager));

        [HttpGet("{reportId}")]
        public async Task<IActionResult> GetReport(Guid reportId)
        {
            _logger.LogInformation("Retrieving report with ID: {ReportId}", reportId);
            byte[]? fileResult = await _reportResultManager.GetReportAsync(reportId);
            return fileResult is null
                ? NotFound("Try again in a few minutes") //the manager should have notified the user but just in case send back a friendly message
                : File(fileResult, "application/octet-stream");
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReports(CancellationToken cancellationToken, [FromBody] ListRequest? request)
        {
            _logger.LogInformation("POST api/customers called");
            request ??= new ListRequest();

            Dictionary<string, IFilterMetaData[]> filters = FilterTransformers.TransformFilters(request);
            PagedResult<IReportSearch> result = await _reportResultManager.GetReportsPagedAsync(filters, request.Page, request.PageSize, cancellationToken);

            return Ok(new { data = result.Data, totalRecordSize = result.TotalRecordSize });
        }
    }
}
