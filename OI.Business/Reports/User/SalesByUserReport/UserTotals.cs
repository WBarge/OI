namespace OI.Business.Reports.User.SalesByUserReport;

/// <summary>
/// Represents aggregated totals for a customer.
/// </summary>
internal class UserTotals
{
    public string Name { get; set; } = string.Empty;
    public long OrderCount { get; set; }
    public decimal Total { get; set; } = decimal.Zero;
}
