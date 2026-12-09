using Microsoft.Extensions.Logging;
using OI.Common.Extensions.Comparison;
using OI.Common.Extensions.Formatting;
using OI.Glue.Models.Jobs;
using OI.Glue.Models.Products;
using OI.Glue.Services;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace OI.Business.Reports.Product.ProductPriceInconsistencyReport;

internal class ProductPriceInconsistency(ILogger<ProductPriceInconsistency> logger, Guid reportId, ICompanyProfileService companyProfileService, IProductService productService) : BaseReport(reportId, logger)
{
    private readonly ILogger<ProductPriceInconsistency> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly ICompanyProfileService _companyProfileService = companyProfileService ?? throw new ArgumentNullException(nameof(companyProfileService));
    
    private readonly IProductService _productService = productService ?? throw new ArgumentNullException(nameof(productService));
    public override string ReportName { get=>"Product Price Inconsistency"; }

    //report data model
    private ICompanyProfile? _companyProfile;
    private IReadOnlyList<ProductSummary>? _productList;

    //populate the data model for the report
    protected override async Task BuildDataModelAsync()
    {
        try
        {
            _logger.LogDebug("Building product list report data model.");
            _companyProfile = _companyProfileService.Current;
            _companyProfile.Required(nameof(_companyProfile));
            _productList = await _productService.GetProductsAsync(CancellationToken);
            _productList.Required(nameof(_productList));
            _productList = [.. _productList.Where(p => p.BasePrice > p.Price)];
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An error occurred while building the product list report data model.");
            throw;
        }
    }

    protected override Task<IDocument> BuildReportDocumentAsync()
    {
        try
        {
            // The data model has already been built in BuildDataModelAsync,
            // so we can use it to create the report document.
            // The model should have been validated in BuildDataModelAsync, so we can assume it is valid here.
            _logger.LogDebug("Building product list report document.");
            IDocument document = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.Margin(1.3F, Unit.Centimetre);
                    page.Header().Container().CreateInternalLetterHead(ReportName,_companyProfile);
                    page.Content().Container()
                        .Column(column =>
                        {
                            column.Item().PaddingTop(20).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(5);//name
                                    columns.RelativeColumn(4);//sku
                                    columns.RelativeColumn(2);//base price
                                    columns.RelativeColumn(2);//price
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Padding(5).Text("Name");
                                    header.Cell().Padding(5).Text("SKU");
                                    header.Cell().Padding(5).Text("Base Price").AlignRight();
                                    header.Cell().Padding(5).Text("Price").AlignRight();
                                });
                                if (_productList == null || !_productList.Any())
                                {
                                    table.Cell().ColumnSpan(4).PaddingVertical(5).Text("All looks good for product pricing").FontSize(10);
                                }
                                else
                                {
                                    foreach (ProductSummary item in _productList!)
                                    {
                                        table.Cell().Padding(5).Text(item.Name);
                                        table.Cell().Padding(5).Text(item.Sku);
                                        table.Cell().Padding(5).Text(item.BasePrice.ToCurrency()).AlignRight();
                                        table.Cell().Padding(5).Text(item.Price.ToCurrency()).AlignRight();
                                    }
                                }
                            });
                        });
                });
            });
            return Task.FromResult(document);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An error occurred while building the product list report document.");
            return Task.FromException<IDocument>(exception);
        }

    }
}