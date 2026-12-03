using OI.Data.Model.Jobs;
using OI.Data.Translators.Internal_Models.Jobs;
using OI.Glue.Models.Jobs;



namespace OI.Data.Translators.Jobs;

internal static class ReportTranslator
{
    internal static IReportSearch ToSearch (this JobResult jobResult)
    {
        ReportSearch returnValue  = new ReportSearch
        {
            Id = jobResult.Id,
            Name = jobResult.Name,
            CreatedBy = jobResult.CreatedBy,
            Created = jobResult.Created,
            IsReport = jobResult.IsReport,
        };
        return returnValue;
    }
}