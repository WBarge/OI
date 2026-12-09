namespace OI.Glue.Models.Products;

/// <summary>
/// A product as returned by the ProductManager service (api/Products).
/// A plain record so the application projects that use it do not need a reference to ProductManager.Glue.
/// </summary>
public sealed record ProductSummary(
    Guid Id,
    string Name,
    string? ShortDescription,
    string? Sku,
    decimal BasePrice,
    decimal Price,
    decimal BaseCost,
    decimal Cost,
    decimal Estimated,
    bool NonTaxable,
    string? Description);