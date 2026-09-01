namespace MercadoMultiverso.Orders.Application.Abstractions.Catalog;

public interface ICatalogService
{
    Task<CatalogProduct?> GetProductByIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}
