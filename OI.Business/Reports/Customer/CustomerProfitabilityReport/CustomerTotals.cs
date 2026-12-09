namespace OI.Business.Reports.Customer.CustomerProfitabilityReport;

/// <summary>
/// Represents aggregated totals for a customer.
/// </summary>
internal class CustomerTotals
{
    public string Name { get; set; } = string.Empty;
    public long OrderCount { get; set; } = 0;
    public decimal TotalSpent { get; set; } = decimal.Zero;
    public decimal Profit { get; set; } = decimal.Zero;
}
