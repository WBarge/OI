using Microsoft.Extensions.Logging;
using OI.Business.Reports.Product.ProductListReport;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Reporting;

namespace OI.Business.Managers.Reporting;

internal class ProductReportManager(ILogger<ProductReportManager> logger,IReportOrchestrator reportOrchestrator) : IProductReportManager
{
    private readonly ILogger<ProductReportManager> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IReportOrchestrator _reportOrchestrator = reportOrchestrator ?? throw new ArgumentNullException(nameof(reportOrchestrator));

    public async Task CreateProductList(Guid reportId,string userName, string userId, CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));

        _logger.LogInformation("Starting Product List report generation , ReportId: {ReportId}, User: {UserName}", reportId, userName);
        await _reportOrchestrator.CreateAndSaveReport<ProductList>(reportId, $"Product List", userName, userId, token, []);
        _logger.LogInformation("Successfully generated and saved Product List report for ReportId: {ReportId}", reportId);
    }
}