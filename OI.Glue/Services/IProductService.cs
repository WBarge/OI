using OI.Glue.Models.Products;

namespace OI.Glue.Services;

public interface IProductService
{
    /// <summary>
    /// Gets every product known to the ProductManager service.
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    Task<IReadOnlyList<ProductSummary>> GetProductsAsync(CancellationToken cancellationToken = default);
}