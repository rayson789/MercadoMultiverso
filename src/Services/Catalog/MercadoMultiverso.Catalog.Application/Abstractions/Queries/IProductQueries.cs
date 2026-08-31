using MercadoMultiverso.Catalog.Application.Common.Pagination;
using MercadoMultiverso.Catalog.Application.Products;

namespace MercadoMultiverso.Catalog.Application.Abstractions.Queries;

public interface IProductQueries
{
    Task<PagedResult<GetProductsResult>> GetPagedAsync(int page, int pageSize, string? search, Guid? categoryId, CancellationToken cancellationToken = default);
}
