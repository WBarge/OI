using Microsoft.Extensions.Logging;
using OI.Business.Reports.Product.ProductListReport;
using OI.Business.Reports.Product.ProductPriceInconsistencyReport;
using OI.Business.Reports.Product.ProductProfitabilityReport;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Reporting;
using OI.Glue.Models.Orders;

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

    public async Task CreateProductProfitability(Guid reportId, 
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


        _logger.LogInformation("Starting Product Profitability report generation , ReportId: {ReportId}, User: {UserName}", reportId, userName);
        (string Name, object? Value)[] reportParameters =
        [
            ("StartDate", startDate),
            ("EndDate", endDate),
            ("OrderStatus", orderStatus)
        ];
        await _reportOrchestrator.CreateAndSaveReport<ProductProfitability>(reportId, $"Product Profitability Report", userName, userId, token, reportParameters);

        _logger.LogInformation("Successfully generated and saved Product Profitability report for ReportId: {ReportId}", reportId);

    }

    public async Task CreateProductPriceInconsistency(Guid reportId,string userName, string userId, CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        userId.Required(nameof(userId));

        _logger.LogInformation("Starting Product Price Inconsistency report generation , ReportId: {ReportId}, User: {UserName}", reportId, userName);
        await _reportOrchestrator.CreateAndSaveReport<ProductPriceInconsistency>(reportId, $"Product Price Inconsistency", userName, userId, token, []);
        _logger.LogInformation("Successfully generated and saved Product Price Inconsistency report for ReportId: {ReportId}", reportId);
    }

}