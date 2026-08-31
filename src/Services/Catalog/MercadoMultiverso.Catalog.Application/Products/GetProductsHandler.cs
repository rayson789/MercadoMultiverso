using MercadoMultiverso.Catalog.Application.Abstractions.Queries;
using MercadoMultiverso.Catalog.Application.Common.Pagination;

namespace MercadoMultiverso.Catalog.Application.Products;

public sealed class GetProductsHandler
{
    private readonly IProductQueries _productQueries;

    public GetProductsHandler(IProductQueries productQueries)
    {
        _productQueries = productQueries;
    }

    public async Task<PagedResult<GetProductsResult>> HandleAsync(GetProductsQuery query, CancellationToken cancellationToken = default)
    {
        var page = query.Page < 1
            ? 1
            : query.Page;

        var pageSize = Math.Clamp(
            query.PageSize,
            1,
            100);

        return await _productQueries.GetPagedAsync(
            page,
            pageSize,
            query.Search,
            query.CategoryId,
            cancellationToken);
    }
}