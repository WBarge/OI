
using OI.Glue.Models.Products;
using OI.Glue.Services;

namespace OI.Integration.Products;

/// <summary>
/// Calls the ProductManager.Service web API. The HttpClient is configured in IntegrationDi.AddProductManagerClient
/// (base address and the service token), so this class only knows about routes and payloads.
/// </summary>
public sealed class ProductManagerClient(HttpClient http) : IProductService
{
    // Shape of the reply from POST api/Products: { data: [...], totalRecordSize: n }
    private sealed record ListResponse(List<ProductSummary> Data, int TotalRecordSize);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductSummary>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        // An empty body is fine: the API then uses page 1 and its own maximum page size.
        using HttpResponseMessage response = await http.PostAsJsonAsync("api/Products", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();

        ListResponse body = await response.Content.ReadFromJsonAsync<ListResponse>(cancellationToken)
                            ?? throw new InvalidOperationException("Empty response from ProductManager.Service.");
        return body.Data;
    }
}