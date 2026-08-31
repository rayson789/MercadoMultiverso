using MercadoMultiverso.Catalog.Domain.Products;

namespace MercadoMultiverso.Catalog.Application.Abstractions.Persistence;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
