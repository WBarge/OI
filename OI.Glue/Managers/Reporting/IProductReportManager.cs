namespace OI.Glue.Managers.Reporting;

public interface IProductReportManager
{
    Task CreateProductList(Guid reportId, string userName, string userId, CancellationToken token = default);
}