using MercadoMultiverso.Catalog.Application.Abstractions.Queries;
using MercadoMultiverso.Catalog.Application.Common.Pagination;
using MercadoMultiverso.Catalog.Application.Products;
using MercadoMultiverso.Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace MercadoMultiverso.Catalog.Infrastructure.Persistence.Queries;

public sealed class ProductQueries : IProductQueries
{
    private readonly CatalogDbContext _dbContext;
    public ProductQueries(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<GetProductsResult>> GetPagedAsync(int page, int pageSize, string? search, Guid? categoryId, CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = _dbContext.Products
            .AsNoTracking();

        query = query.Where(product => product.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();

            query = query.Where(product =>
                product.Name.Contains(normalizedSearch));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product =>
                product.CategoryId == categoryId.Value);
        }

        var totalCount = await query.CountAsync(
            cancellationToken);

        var items = await query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new GetProductsResult(
                product.Id,
                product.Name,
                product.Description,
                product.CategoryId,
                product.Price.Amount,
                product.Price.Currency,
                product.IsActive))
            .ToListAsync(cancellationToken);

        return new PagedResult<GetProductsResult>(
            items,
            page,
            pageSize,
            totalCount);
    }
}
