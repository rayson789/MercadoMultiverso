using MercadoMultiverso.Catalog.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MercadoMultiverso.Catalog.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly CatalogDbContext _dbContext;

    public CategoryRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) 
    {
        return await _dbContext.Categories
            .AnyAsync(
                p => p.Id == id,
                cancellationToken);
    }
}

