using OI.Glue.Models.Jobs;

namespace OI.Glue.Repos;

public interface ICompanyRepo
{
    ICompanyProfile? GetCompanyProfile();
    Task UpsertAsync(ICompanyProfile profile, CancellationToken cancellationToken = default);
}