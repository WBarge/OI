using OI.Glue.Models.Common;
using OI.Glue.Models.Jobs;

namespace OI.Reporting.Managers;

public interface IReportResultManager
{
    Task<byte[]?> GetReportAsync(Guid reportId, CancellationToken token = default);
    Task<PagedResult<IReportSearch>> GetReportsPagedAsync(Dictionary<string, IFilterMetaData[]> filters, int? requestPage, int? requestPageSize, CancellationToken cancellationToken);
}