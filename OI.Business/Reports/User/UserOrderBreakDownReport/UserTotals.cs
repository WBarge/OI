namespace OI.Business.Reports.User.UserOrderBreakDownReport;

public class UserTotals
{
    public string Name { get; set; }
    public long Quotes { get; set; }
    public long Estimated { get; set; }
    public long Ordered { get; set; }
    public long Completed { get; set; }
    public long Invoiced { get; set; }
    public long Canceled { get; set; }
}