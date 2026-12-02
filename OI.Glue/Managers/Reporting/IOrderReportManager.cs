namespace OI.Glue.Managers.Reporting;

public interface IOrderReportManager
{
    Task CreateEstimateAsync(Guid reportId, Guid orderId, string userName, string userId, CancellationToken token = default);

    Task CreateOrderAsync(Guid reportId, Guid orderId, string userName, string userId, CancellationToken token = default);

    Task CreateInvoiceAsync(Guid reportId, Guid orderId, string userName, string userId, CancellationToken token = default);
}