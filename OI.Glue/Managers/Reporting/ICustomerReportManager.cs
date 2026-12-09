using OI.Glue.Models.Orders;

namespace OI.Glue.Managers.Reporting;

public interface ICustomerReportManager
{
    /// <summary>
    /// Creates and saves a Customer List report.
    /// </summary>
    /// <param name="reportId">The identifier of the report to create.</param>
    /// <param name="userName">The name of the user requesting the report.</param>
    /// <param name="userId">The identifier of the user requesting the report.</param>
    /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task CreateCustomerList(Guid reportId, string userName, string userId, CancellationToken token = default);

    /// <summary>
    /// Creates a customer order list for a report.
    /// </summary>
    /// <param name="reportId">The identifier of the report.</param>
    /// <param name="userName">The name of the user creating the order list.</param>
    /// <param name="userId">The identifier of the user creating the order list.</param>
    /// <param name="startDate">The optional start date used to filter orders.</param>
    /// <param name="endDate">The optional end date used to filter orders.</param>
    /// <param name="customerId">The optional identifier of the customer whose orders are included.</param>
    /// <param name="orderStatus">The status used to filter orders.</param>
    /// <param name="token">The token used to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task CreateCustomerOrderList(Guid reportId, 
        string userName, 
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        Guid? customerId,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default);

    /// <summary>
    /// Creates the profitability report for a customer.
    /// </summary>
    /// <param name="reportId">The identifier of the report.</param>
    /// <param name="userName">The name of the user creating the report.</param>
    /// <param name="userId">The identifier of the user creating the report.</param>
    /// <param name="startDate">The start of the reporting period, or <see langword="null"/> for no start date.</param>
    /// <param name="endDate">The end of the reporting period, or <see langword="null"/> for no end date.</param>
    /// <param name="customerId">The identifier of the customer to report, or <see langword="null"/> for all customers.</param>
    /// <param name="orderStatus">The order status to include in the report.</param>
    /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous report creation operation.</returns>
    Task CreateCustomerProfitability(Guid reportId, 
        string userName, 
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        Guid? customerId,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default);
}