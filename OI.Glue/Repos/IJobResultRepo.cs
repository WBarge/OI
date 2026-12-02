using OI.Glue.Models.Common;
using OI.Glue.Models.Jobs;

namespace OI.Glue.Repos;

public interface IJobResultRepo
{
    Task CreateJobResultPlaceholderAsync(Guid jobId, string jobName, string creatorName, bool isReport, CancellationToken token);
    Task SaveJobResultAsync(Guid reportId, string reportName, byte[] reportResult, CancellationToken token);
    Task<ResultFile> GetResultFileAsync(Guid reportId, CancellationToken token);
    Task<IEnumerable<IReportSearch>> FindPagedReportRecordsAsync(Dictionary<string, IFilterMetaData[]> filters, int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<long> GetReportCountAsync(Dictionary<string, IFilterMetaData[]> filters, CancellationToken cancellationToken);
}