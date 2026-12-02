using OI.Glue.Models.Jobs;
using OI.Glue.Repos;
using OI.Glue.Services;

namespace OI.Business.Service;

/// <summary>
/// Controls the current company profile
/// </summary>
/// <remarks>The initial profile is loaded from the repository and replacement operations persist the supplied
/// profile asynchronously.</remarks>
public class CompanyProfileService: ICompanyProfileService
{
    private readonly ICompanyRepo _companyRepo;

    public CompanyProfileService(ICompanyRepo companyRepo)
    {
        _companyRepo = companyRepo ?? throw new ArgumentNullException(nameof(companyRepo));
        Current = _companyRepo.GetCompanyProfile();
    }

    /// <summary>
    /// Gets the current company profile.
    /// </summary>
    public ICompanyProfile? Current { get;private set; }

    /// <summary>
    /// Replaces or inserts the specified company profile.
    /// </summary>
    /// <param name="profile">The company profile to persist.</param>
    /// <param name="cancellationToken">The cancellation token for the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ReplaceAsync(ICompanyProfile profile, CancellationToken cancellationToken= default)
    { 
        await  _companyRepo.UpsertAsync(profile, cancellationToken);
        this.Current = profile;
    }
}