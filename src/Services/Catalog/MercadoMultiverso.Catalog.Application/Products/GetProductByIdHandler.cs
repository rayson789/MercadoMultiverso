using MercadoMultiverso.Catalog.Application.Abstractions.Persistence;

namespace MercadoMultiverso.Catalog.Application.Products;

public sealed class GetProductByIdHandler
{
    private readonly IProductRepository _productRepository;
    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<GetProductByIdResult> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            query.Id,
            cancellationToken);

        if (product is null)
            return null;

        return new GetProductByIdResult(
            product.Id,
            product.Name,
            product.Description,
            product.CategoryId,
            product.Price.Amount,
            product.Price.Currency,
            product.IsActive,
            product.CreatedAtUtc);
    }
}
