using MercadoMultiverso.Orders.Application.Abstractions.Catalog;
using System.Net;
using System.Net.Http.Json;

namespace MercadoMultiverso.Orders.Infrastructure.Catalog;

public sealed class CatalogService : ICatalogService
{
    private readonly HttpClient _httpClient;

    public CatalogService(
        HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CatalogProduct?> GetProductByIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        using var response =
            await _httpClient.GetAsync(
                $"api/products/{productId}",
                cancellationToken);

        if (response.StatusCode ==
            HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<CatalogProduct>(
                cancellationToken);
    }
}
