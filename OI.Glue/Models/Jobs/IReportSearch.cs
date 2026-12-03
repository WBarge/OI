namespace OI.Glue.Models.Jobs;

public interface IReportSearch
{
    Guid Id { get; set; }
    string Name { get; set; }
    string CreatedBy { get; set; }
    DateTime Created { get; set; }
    bool IsReport { get; set; }
}