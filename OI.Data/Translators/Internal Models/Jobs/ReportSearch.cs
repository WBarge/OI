using OI.Glue.Models.Jobs;

namespace OI.Data.Translators.Internal_Models.Jobs;

public class ReportSearch : IReportSearch
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string CreatedBy { get; set; }
    public DateTime Created { get; set; }
    public bool IsReport { get; set; }
}