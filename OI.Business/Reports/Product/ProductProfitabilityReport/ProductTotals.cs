namespace OI.Business.Reports.Product.ProductProfitabilityReport;

/// <summary>
/// Represents aggregated totals for a customer.
/// </summary>
internal class ProductTotals
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public decimal Price { get; set; }
    public long OrderCount { get; set; }
    public decimal Profit { get; set; } = decimal.Zero;
}
