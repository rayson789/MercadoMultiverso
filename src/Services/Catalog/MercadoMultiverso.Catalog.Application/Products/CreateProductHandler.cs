using MercadoMultiverso.Catalog.Application.Abstractions.Persistence;
using MercadoMultiverso.Catalog.Application.Common.Exceptions;
using MercadoMultiverso.Catalog.Domain.Products;
using MercadoMultiverso.Catalog.Domain.ValueObjects;

namespace MercadoMultiverso.Catalog.Application.Products;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public CreateProductHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<CreateProductResult> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var price = new Money(
            command.Price,
            command.Currency);

        var product = new Product(
            command.Name,
            command.Description,
            command.CategoryId,
            price);

        var categoryExists =
            await _categoryRepository.ExistsAsync(
                product.CategoryId,
                cancellationToken);

        if (!categoryExists)
        {
            throw new CategoryNotFoundException(
                product.CategoryId);
        }

        await _productRepository.AddAsync(
            product,
            cancellationToken);

        return new CreateProductResult(
            product.Id,
            product.Name,
            product.Price.Amount,
            product.Price.Currency);
    }
}
