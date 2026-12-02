using Microsoft.EntityFrameworkCore;
using OI.Data.Contexts;
using OI.Data.Model.Jobs;
using OI.Data.Translators.Jobs;
using OI.Glue.Models.Jobs;
using OI.Glue.Repos;

namespace OI.Data.Repos.Jobs;

internal class CompanyRepo(OiReportingDbContext serviceDbContext): BaseEfRepo<OiReportingDbContext,ConfiguredCompany>(serviceDbContext), ICompanyRepo
{
    public ICompanyProfile? GetCompanyProfile()
    {
        ConfiguredCompany? configuredCompany = ((OiReportingDbContext)DbContext).CompanyConfiguration
            .Include(c => c.Result)
            .FirstOrDefault();

        return configuredCompany?.Translate();
    }

    public async Task UpsertAsync(ICompanyProfile profile, CancellationToken cancellationToken = default)
    {
        ConfiguredCompany? existingCompany = await GetFirstRecordAsync(cancellationToken);

        if (existingCompany == null)
        {
            ConfiguredCompany newCompany = new ConfiguredCompany
            {
                Id = Guid.NewGuid(),
                CompanyName = profile.CompanyName,
                CompanyAddress = profile.CompanyAddress,
                CompanyCity = profile.CompanyCity,
                CompanyState = profile.CompanyState,
                CompanyZip = profile.CompanyZip,
                CompanyEmail = profile.CompanyEmail,
                CompanyPhone = profile.CompanyPhone,
                CompanyContactName = profile.CompanyContactName,
                CompanyContactEmail = profile.CompanyContactEmail,
                CompanyContactPhone = profile.CompanyContactPhone,
                Result = profile.LogoFile != null
                    ? new StoredFile { FileName = profile.LogoResourceName, FileContents = profile.LogoFile }
                    : null
            };

            await InsertAsync(newCompany, cancellationToken);
        }
        else
        {
            existingCompany.CompanyName = profile.CompanyName;
            existingCompany.CompanyAddress = profile.CompanyAddress;
            existingCompany.CompanyCity = profile.CompanyCity;
            existingCompany.CompanyState = profile.CompanyState;
            existingCompany.CompanyZip = profile.CompanyZip;
            existingCompany.CompanyEmail = profile.CompanyEmail;
            existingCompany.CompanyPhone = profile.CompanyPhone;
            existingCompany.CompanyContactName = profile.CompanyContactName;
            existingCompany.CompanyContactEmail = profile.CompanyContactEmail;
            existingCompany.CompanyContactPhone = profile.CompanyContactPhone;

            if (profile.LogoFile != null)
            {
                existingCompany.Result ??= new StoredFile
                {
                    FileName = string.Empty,
                    FileContents = []
                };
                existingCompany.Result.FileName = profile.LogoResourceName;
                existingCompany.Result.FileContents = profile.LogoFile;
            }
            //TODO - look into this orphaning the old stored file - at the DB level currently if you delete the stored file it will
            //     cascade and delete the company record.  The issue was reported by AI and maybe BS!
            Update(existingCompany);
        }

        await SaveAsync(cancellationToken);
    }
}