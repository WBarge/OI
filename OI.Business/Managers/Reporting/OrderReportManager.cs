using Microsoft.Extensions.Logging;
using OI.Business.Reports.Order.EstimateReport;
using OI.Business.Reports.Order.InvoiceReport;
using OI.Business.Reports.Order.OrderReport;
using OI.Business.Service;
using OI.Common.Extensions.Comparison;
using OI.Glue.Managers.Order;
using OI.Glue.Managers.Reporting;
using OI.Glue.Models.Orders;


namespace OI.Business.Managers.Reporting;

/// <summary>
/// This is the entry point for reports that are order-centric.
/// Parameters to any report entry point should be able to be serialized and deserialized, so that the report can be generated in a background process.
/// </summary>
internal class OrderReportManager(ILogger<OrderReportManager> logger, IReportOrchestrator orchestrator,IOrderManager orderManager) : IOrderReportManager
{
    private readonly ILogger<OrderReportManager> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IReportOrchestrator _orchestrator = orchestrator ?? throw new ArgumentNullException(nameof(orchestrator));
    private readonly IOrderManager _orderManager = orderManager ?? throw new ArgumentNullException(nameof(orderManager));

    /// <summary>
    /// Asynchronously creates an estimate report for a given order.
    /// </summary>
    /// <param name="reportId">
    ///     A unique identifier for the report. This ID is used to retrieve the report later.
    /// </param>
    /// <param name="orderId">
    ///     The unique identifier of the order for which the estimate report is being generated.
    /// </param>
    /// <param name="userName">
    ///     The name of the user initiating the report creation. This will be stored as the creator of the report.
    /// </param>
    /// <param name="userId"></param>
    /// <param name="token">
    ///     A cancellation token that can be used to cancel the operation. Defaults to <see cref="CancellationToken.None"/>.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
    public async Task CreateEstimateAsync(Guid reportId, Guid orderId, string userName, string userId, CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        orderId.Required(nameof(orderId));
        userId.Required(nameof(userId));

        _logger.LogInformation("Starting estimate report generation for OrderId: {OrderId}, ReportId: {ReportId}, User: {UserName}", orderId, reportId, userName);

        IOrder? order = await _orderManager.GetOrderByIdAsync(orderId, token);
        if (order == null)
        {
            _logger.LogError("Order not found for OrderId: {OrderId}", orderId);
            throw new InvalidOperationException("Order not found");
        }

        string reportingName = $"Estimate for order#  {order.OrderNumber}";
        await _orchestrator.CreateAndSaveReport<EstimateReport>(reportId, reportingName, userName, userId, token, ("OrderId", orderId));

       _logger.LogInformation("Successfully generated and saved estimate report for ReportId: {ReportId}", reportId);
    }

    /// <summary>
    /// Asynchronously creates an order report for a given order.
    /// </summary>
    /// <param name="reportId">
    ///     A unique identifier for the report. This ID is used to retrieve the report later.
    /// </param>
    /// <param name="orderId">
    ///     The unique identifier of the order for which the order report is being generated.
    /// </param>
    /// <param name="userName">
    ///     The name of the user initiating the report creation. This will be stored as the creator of the report.
    /// </param>
    /// <param name="userId"></param>
    /// <param name="token">
    ///     A cancellation token that can be used to cancel the operation. Defaults to <see cref="CancellationToken.None"/>.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
    /// </exception>
    public async Task CreateOrderAsync(Guid reportId, Guid orderId, string userName, string userId, CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        orderId.Required(nameof(orderId));
        userId.Required(nameof(userId));

        _logger.LogInformation("Starting order report generation for OrderId: {OrderId}, ReportId: {ReportId}, User: {UserName}", orderId, reportId, userName);

        IOrder? order = await _orderManager.GetOrderByIdAsync(orderId, token);
        if (order == null)
        {
            _logger.LogError("Order not found for OrderId: {OrderId}", orderId);
            throw new InvalidOperationException("Order not found");
        }

        string reportingName = $"Order document for order# {order.OrderNumber}";
        await _orchestrator.CreateAndSaveReport<OrderReport>(reportId, reportingName, userName, userId, token, ("OrderId", orderId));

        _logger.LogInformation("Successfully generated and saved order report for ReportId: {ReportId}", reportId);
    }

    /// <summary>
    /// Asynchronously creates an invoice report for a given order.
    /// </summary>
    /// <param name="reportId">
    ///     A unique identifier for the report. This ID is used to retrieve the report later.
    /// </param>
    /// <param name="orderId">
    ///     The unique identifier of the order for which the order report is being generated.
    /// </param>
    /// <param name="userName">
    ///     The name of the user initiating the report creation. This will be stored as the creator of the report.
    /// </param>
    /// <param name="userId"></param>
    /// <param name="token">
    ///     A cancellation token that can be used to cancel the operation. Defaults to <see cref="CancellationToken.None"/>.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
    /// </exception>
    public async Task CreateInvoiceAsync(Guid reportId, Guid orderId, string userName, string userId, CancellationToken token = default)
    {
        reportId.Required(nameof(reportId));
        userName.Required(nameof(userName));
        orderId.Required(nameof(orderId));
        userId.Required(nameof(userId));

        _logger.LogInformation(
            "Starting Invoice report generation for OrderId: {OrderId}, ReportId: {ReportId}, User: {UserName}", orderId, reportId, userName);

        IOrder? order = await _orderManager.GetOrderByIdAsync(orderId, token);
        if (order == null)
        {
            _logger.LogError("Order not found for OrderId: {OrderId}", orderId);
            throw new InvalidOperationException("Order not found");
        }

        string reportingName = $"Invoice for order# {order.OrderNumber}";
        await _orchestrator.CreateAndSaveReport<InvoiceReport>(reportId, reportingName, userName, userId, token, ("OrderId", orderId));

        _logger.LogInformation("Successfully generated and saved invoice report for ReportId: {ReportId}", reportId);
    }

}