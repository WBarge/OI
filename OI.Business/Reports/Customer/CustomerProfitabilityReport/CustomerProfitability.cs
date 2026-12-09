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
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global

namespace OI.Business.Reports.Customer.CustomerProfitabilityReport;

// ReSharper disable once UnusedType.Global
internal class CustomerProfitability(ILogger<CustomerProfitability> logger,Guid reportId,ICompanyProfileService companyProfileService,IOrderManager orderManager):BaseReport(reportId,logger)
{
    private readonly ILogger<CustomerProfitability> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    private readonly ICompanyProfileService _companyProfileService = companyProfileService ?? throw new ArgumentNullException(nameof(companyProfileService));

    private readonly IOrderManager _orderManager = orderManager ?? throw new ArgumentNullException(nameof(orderManager));

    public override string ReportName { get => "Customer Profitability"; }

    //report parameters
    public DateTime? StartDate { get; set; } = null;
    public DateTime? EndDate { get; set; } = null;
    public Guid? CustomerId { get; set; } = null;
    public OrderStatus OrderStatus { get; set; } = OrderStatus.None;//none means all statuses, otherwise filter by the selected status

    //report data model
    private ICompanyProfile? _companyProfile;
    private Dictionary<Guid, CustomerTotals> _reportData;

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
            IEnumerable<IOrderSearch> orders = await _orderManager.GetAllOrdersInShortVersion(OrderStatus, CustomerId, StartDate, EndDate, CancellationToken);
            _reportData = new Dictionary<Guid, CustomerTotals>();
            if (orders.Any())
            {
                foreach (IOrderSearch order in orders)
                {
#pragma warning disable IDE0018
                    CustomerTotals currentCustomerTotals;
#pragma warning restore IDE0018
                    if (!_reportData.TryGetValue(order.CustomerId, out currentCustomerTotals!))
                    {
                        currentCustomerTotals = new CustomerTotals();
                        currentCustomerTotals.Name = order.CustomerName;
                        _reportData.Add(order.CustomerId, currentCustomerTotals);
                    }

                    IOrder? orderDetail = await _orderManager.GetOrderByIdAsync(order.Id, CancellationToken);
                    if (orderDetail == null)
                    {
                        //defensive code - should not happen
                        continue;
                    }

                    UpdateCustomerTotals(orderDetail, currentCustomerTotals);

                }
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An error occurred while building the {ReportName} report data model.",
                ReportName);
            throw;
        }
    }

    /// <summary>
    /// Updates the order count, total spent, and profit totals for a customer.
    /// </summary>
    /// <param name="orderDetail">The order used to update the customer totals.</param>
    /// <param name="currentCustomerTotals">The customer totals to update.</param>
    private void UpdateCustomerTotals(IOrder orderDetail, CustomerTotals currentCustomerTotals)
    {
        currentCustomerTotals.OrderCount++;
        currentCustomerTotals.TotalSpent += orderDetail.Total;
        decimal totalCost = orderDetail.OrderItems.Sum(oi => oi.Cost*oi.Quantity);
        currentCustomerTotals.Profit += (orderDetail.Total - totalCost);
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
                                    columns.RelativeColumn(4); //Order Count
                                    columns.RelativeColumn(4); //Total Spent
                                    columns.RelativeColumn(4); //Profit
                                });

                                table.Header(header =>
                                {
                                    header.Cell().BorderBottom(1).Text("Name").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignCenter();
                                    header.Cell().BorderBottom(1).Text("Order Count").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignCenter();
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Total Spent").FontColor(Colors.Blue.Darken4)
                                        .FontSize(12).AlignRight();
                                    header.Cell().BorderBottom(1).PaddingRight(5).Text("Profit").FontColor(Colors.Blue.Darken4).FontSize(12).AlignRight();
                                });
                                if (_reportData == null || !_reportData.Values.Any())
                                {
                                    table.Cell().ColumnSpan(4).PaddingVertical(5)
                                        .Text("No orders found for the selected criteria.").FontSize(10);
                                }
                                else
                                {
                                    foreach (CustomerTotals item in _reportData.Values)
                                    {
                                        table.Cell().PaddingVertical(5).Text(item.Name).FontSize(10).AlignCenter();
                                        table.Cell().PaddingVertical(5).Text(item.OrderCount.ToString()).FontSize(10).AlignCenter();
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text(item.TotalSpent.ToCurrency()).FontSize(10)
                                            .AlignRight();
                                        table.Cell().PaddingVertical(5).PaddingRight(5).Text(item.Profit.ToCurrency())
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