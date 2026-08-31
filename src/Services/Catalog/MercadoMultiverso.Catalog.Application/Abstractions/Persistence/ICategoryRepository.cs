using MercadoMultiverso.Catalog.Domain.Categories;

namespace MercadoMultiverso.Catalog.Application.Abstractions.Persistence;

public interface ICategoryRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetAllAsync( CancellationToken cancellationToken = default);
}
