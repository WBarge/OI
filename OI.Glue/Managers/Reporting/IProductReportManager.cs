using OI.Glue.Models.Orders;

namespace OI.Glue.Managers.Reporting;

public interface IProductReportManager
{
    Task CreateProductList(Guid reportId, string userName, string userId, CancellationToken token = default);

    Task CreateProductProfitability(Guid reportId, 
        string userName, 
        string userId,
        DateTime? startDate,
        DateTime? endDate,
        OrderStatus orderStatus = OrderStatus.None,
        CancellationToken token = default);

    Task CreateProductPriceInconsistency(Guid reportId,string userName, string userId, CancellationToken token = default);
}