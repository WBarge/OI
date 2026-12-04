using System.Globalization;
using Microsoft.Extensions.Logging;
using OI.Common.Extensions.Comparison;
using OI.Common.Extensions.Formatting;
using OI.Glue.Managers.Order;
using OI.Glue.Models.Jobs;
using OI.Glue.Models.Orders;
using OI.Glue.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OI.Business.Reports.Customer.CustomerOrderListReport;

internal class CustomerOrderList(ILogger<CustomerOrderList> logger,Guid reportId,ICompanyProfileService companyProfileService,IOrderManager orderManager):BaseReport(reportId, logger)
{
    private readonly ILogger<CustomerOrderList> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly ICompanyProfileService _companyProfileService = companyProfileService ?? throw new ArgumentNullException(nameof(companyProfileService));
    private readonly IOrderManager _orderManager = orderManager ?? throw new ArgumentNullException(nameof(orderManager));


    public override string ReportName
    {
        get => "Orders By Customer";
    }

    //report parameters
    public DateTime? StartDate { get; set; } = null;
    public DateTime? EndDate { get; set; } = null;
    public Guid? CustomerId { get; set; } = null;
    public OrderStatus OrderStatus { get; set; } = OrderStatus.None;//none means all statuses, otherwise filter by the selected status


    //report data model
    private ICompanyProfile? _companyProfile;
    private IEnumerable<IOrderSearch>? _orders;

    //populate the data model
    protected override async Task BuildDataModelAsync()
    {
        try
        {
            //if any of the required data is missing, throw an exception to prevent report generation
            _logger.LogDebug("Building {ReportName} report data model.", ReportName);
            _companyProfile = _companyProfileService.Current;
            _companyProfile.Required(nameof(_companyProfile));
            _orders = await _orderManager.GetAllOrdersInShortVersion(OrderStatus,CustomerId,StartDate,EndDate,CancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An error occurred while building the {ReportName} report data model.", ReportName);
            throw;
        }
    }

        //generate the report using the data model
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
                    page.Header().Container().CreateInternalLetterHead(ReportName,_companyProfile);
                    page.Content().Container()
                        .Column(column =>
                        {
                            column.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);//order number
                                    columns.RelativeColumn(3);//order date
                                    columns.RelativeColumn(3);//Status
                                    columns.RelativeColumn(7);//name
                                    columns.RelativeColumn(7);//order total
                                });

                                table.Header(header =>
                                {
                                    header.Cell().BorderBottom(1).Text("Order #").FontColor(Colors.Blue.Darken4).FontSize(12).AlignCenter();
                                    header.Cell().BorderBottom(1).Text("Order Date").FontColor(Colors.Blue.Darken4).FontSize(12);
                                    header.Cell().BorderBottom(1).Text("Order Status").FontColor(Colors.Blue.Darken4).FontSize(12);
                                    header.Cell().BorderBottom(1).PaddingLeft(10).Text("Customer").FontColor(Colors.Blue.Darken4).FontSize(12);
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Order Total").FontColor(Colors.Blue.Darken4).FontSize(12).AlignRight();
                                });
                                if (_orders == null || !_orders.Any())
                                {
                                    table.Cell().ColumnSpan(4).PaddingVertical(5).Text("No orders found for the selected criteria.").FontSize(10);
                                }
                                else
                                {
                                    foreach (IOrderSearch item in _orders)
                                    {
                                        table.Cell().PaddingVertical(5).Text(item.OrderNumber.ToString()).FontSize(10).AlignCenter();
                                        table.Cell().PaddingVertical(5).Text(item.OrderDate.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)).FontSize(10);
                                        table.Cell().PaddingVertical(5).Text(item.Status.ToString()).FontSize(10);
                                        table.Cell().PaddingVertical(5).PaddingLeft(10).Text(item.CustomerName).FontSize(10);
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text(item.Total.ToCurrency()).FontSize(10).AlignRight();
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
            _logger.LogError(exception, "An error occurred while building the {ReportName} report document.", ReportName);
            return Task.FromException<IDocument>(exception);
        }

    }

}