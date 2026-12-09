using Microsoft.Extensions.Logging;
using OI.Common.Extensions.Comparison;
using OI.Common.Extensions.Formatting;
using OI.Glue.Managers.Order;
using OI.Glue.Models.Jobs;
using OI.Glue.Models.Orders;
using OI.Glue.Models.Products;
using OI.Glue.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OI.Business.Reports.Product.ProductProfitabilityReport;

internal class ProductProfitability(ILogger<ProductProfitability> logger,Guid reportId,ICompanyProfileService companyProfileService,IOrderManager orderManager,IProductService productService):BaseReport(reportId,logger)
{
    private readonly ILogger<ProductProfitability> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    private readonly ICompanyProfileService _companyProfileService = companyProfileService ?? throw new ArgumentNullException(nameof(companyProfileService));

    private readonly IOrderManager _orderManager = orderManager ?? throw new ArgumentNullException(nameof(orderManager));
    private readonly IProductService _productService = productService ?? throw new ArgumentNullException(nameof(productService));

    public override string ReportName { get => "Product Profitability"; }

    //report parameters
    public DateTime? StartDate { get; set; } = null;
    public DateTime? EndDate { get; set; } = null;
    public OrderStatus OrderStatus { get; set; } = OrderStatus.None;//none means all statuses, otherwise filter by the selected status

    //report data model
    private ICompanyProfile? _companyProfile;
    private List<ProductTotals> _reportData;

    /// <summary>
    /// Builds the report data model from the current company profile and matching order data.
    /// </summary>
    /// <remarks>
    /// Logs failures and rethrows exceptions encountered while building the report data
    /// model.
    /// </remarks>
    /// <returns>
    /// A task that represents the asynchronous data model build operation.
    /// </returns>
    protected override async Task BuildDataModelAsync()
    {
        try
        {
            //if any of the required data is missing, throw an exception to prevent report generation
            _logger.LogDebug("Building {ReportName} report data model.", ReportName);
            _companyProfile = _companyProfileService.Current;
            _companyProfile.Required(nameof(_companyProfile));
            IEnumerable<IOrderSearch> orders = await _orderManager.GetAllOrdersInShortVersion(OrderStatus, null, StartDate, EndDate, CancellationToken);
            IReadOnlyList<ProductSummary> products = await _productService.GetProductsAsync(CancellationToken);
            Dictionary<Guid, ProductTotals> dataBuilder = new Dictionary<Guid, ProductTotals>();
            if (orders.Any())
            {
                foreach (IOrderSearch order in orders)
                {
#pragma warning disable IDE0018
                    ProductTotals currentProductTotals = null!;
#pragma warning restore IDE0018
                    IOrder? orderDetail = await _orderManager.GetOrderByIdAsync(order.Id, CancellationToken);
                    if (orderDetail == null)
                    {
                        //defensive code - should not happen
                        continue;
                    }

                    foreach (IOrderItem orderItem in orderDetail.OrderItems)
                    {
                        Guid key = orderItem.ProductId;
                        ProductSummary? productDefinition = products.FirstOrDefault(p => p.Id == key);
                        if (productDefinition == null)
                        {
                            continue;
                        }
                        if (!dataBuilder.TryGetValue(key, out currentProductTotals!))
                        {
                            currentProductTotals = new ProductTotals
                            {
                                Name = productDefinition.Name,
                                Description = productDefinition.ShortDescription,
                                Cost = productDefinition.Cost,
                                Price = productDefinition.Price
                            };
                            dataBuilder.Add(key, currentProductTotals);
                        }
                        currentProductTotals.OrderCount += orderItem.Quantity;
                    }
                }
            }

            _reportData = [.. dataBuilder.Values.OrderBy(r => r.Name, StringComparer.InvariantCultureIgnoreCase)];
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An error occurred while building the {ReportName} report data model.",
                ReportName);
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
            _logger.LogDebug("Building {ReportName} report document.", ReportName);
            IDocument document = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.Letter.Landscape());
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.Header().Container().CreateInternalLetterHead(ReportName, _companyProfile);
                    page.Content().Container()
                        .Column(column =>
                        {
                            column.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(6); //Name
                                    columns.RelativeColumn(4); //Description
                                    columns.RelativeColumn(4); //Cost
                                    columns.RelativeColumn(4); //Price
                                    columns.RelativeColumn(4); //Order Count
                                    columns.RelativeColumn(4); //total cost
                                    columns.RelativeColumn(4); //Profit
                                });

                                table.Header(header =>
                                {
                                    header.Cell().BorderBottom(1).Text("Name").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12);
                                    header.Cell().BorderBottom(1).Text("Description").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12);
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Cost").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignRight();
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Price").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignRight();
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Order Count").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignRight();
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Total Cost").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignRight();
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Profit").FontColor(Colors.Blue.Darken4).FontSize(12).AlignRight();
                                });
                                if (_reportData == null || !_reportData.Any())
                                {
                                    table.Cell().ColumnSpan(4).PaddingVertical(5)
                                        .Text("No orders found for the selected criteria.").FontSize(10);
                                }
                                else
                                {
                                    foreach (ProductTotals item in _reportData)
                                    {
                                        table.Cell().PaddingVertical(5).Text(item.Name).FontSize(10);
                                        table.Cell().PaddingVertical(5).Text(item.Description).FontSize(10);
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text(item.Cost.ToCurrency())
                                            .FontSize(10).AlignRight();
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text(item.Price.ToCurrency())
                                            .FontSize(10).AlignRight();
                                        table.Cell().PaddingVertical(5).Text(item.OrderCount.ToString()).FontSize(10).AlignCenter();
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text((item.Cost*item.OrderCount).ToCurrency())
                                            .FontSize(10).AlignRight();
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text(((item.Price-item.Cost)*item.OrderCount).ToCurrency())
                                            .FontSize(10).AlignRight();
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
            _logger.LogError(exception, "An error occurred while building the {ReportName} report document.",
                ReportName);
            return Task.FromException<IDocument>(exception);
        }

    }
}