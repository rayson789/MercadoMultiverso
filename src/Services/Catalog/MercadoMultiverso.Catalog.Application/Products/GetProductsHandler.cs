using MercadoMultiverso.Catalog.Application.Abstractions.Persistence;
using MercadoMultiverso.Catalog.Application.Common.Pagination;

namespace MercadoMultiverso.Catalog.Application.Products;

public sealed class GetProductsHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<GetProductsResult>> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Page <= 0 ? 1 : query.Page;
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var (products, totalCount) =
            await _productRepository.GetPagedAsync(
                page,
                pageSize,
                query.Search,
                query.CategoryId,
                cancellationToken);

        var items = products
            .Select(product => new GetProductsResult(
                product.Id,
                product.Name,
                product.Description,
                product.CategoryId,
                product.Price.Amount,
                product.Price.Currency,
                product.IsActive,
                product.CreatedAtUtc))
            .ToList();

        return new PagedResult<GetProductsResult>(
            items,
            page,
            pageSize,
            totalCount);
    }
}