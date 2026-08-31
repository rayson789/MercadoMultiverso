using MercadoMultiverso.Catalog.Application.Abstractions.Persistence;
using MercadoMultiverso.Catalog.Application.Common.Exceptions;
using MercadoMultiverso.Catalog.Application.Products;
using MercadoMultiverso.Catalog.Domain.Categories;
using MercadoMultiverso.Catalog.Domain.Products;

namespace MercadoMultiverso.Catalog.UnitTests.Application.Products;

public sealed class CreateProductHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldCreateProduct_WhenCategoryExists()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        var productRepository = new FakeProductRepository();
        var categoryRepository = new FakeCategoryRepository
        {
            CategoryExists = true
        };

        var handler = new CreateProductHandler(
            productRepository,
            categoryRepository);

        var command = new CreateProductCommand(
            "Galinha Interdimensional",
            "Transporte entre dimensões.",
            categoryId,
            299.90m,
            "BRL");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(productRepository.AddedProduct);

        Assert.Equal(
            "Galinha Interdimensional",
            productRepository.AddedProduct.Name);

        Assert.Equal(
            categoryId,
            productRepository.AddedProduct.CategoryId);

        Assert.Equal(299.90m, result.Price);
        Assert.Equal("BRL", result.Currency);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrow_WhenCategoryDoesNotExist()
    {
        // Arrange
        var productRepository = new FakeProductRepository();

        var categoryRepository = new FakeCategoryRepository
        {
            CategoryExists = false
        };

        var handler = new CreateProductHandler(
            productRepository,
            categoryRepository);

        var command = new CreateProductCommand(
            "Portal Portátil",
            "Portal para viagens interdimensionais.",
            Guid.NewGuid(),
            799.90m,
            "BRL");

        // Act
        var action = () => handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<CategoryNotFoundException>(
            action);

        Assert.Null(productRepository.AddedProduct);
    }

    [Fact]
    public async Task HandleAsync_ShouldNotCheckCategory_WhenProductIsInvalid()
    {
        // Arrange
        var productRepository = new FakeProductRepository();

        var categoryRepository = new FakeCategoryRepository
        {
            CategoryExists = true
        };

        var handler = new CreateProductHandler(
            productRepository,
            categoryRepository);

        var command = new CreateProductCommand(
            "",
            "Descrição",
            Guid.NewGuid(),
            100m,
            "BRL");

        // Act
        var action = () => handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(
            action);

        Assert.Equal(
            0,
            categoryRepository.ExistsCallCount);

        Assert.Null(productRepository.AddedProduct);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        public Product? AddedProduct { get; private set; }

        public Task AddAsync(
            Product product,
            CancellationToken cancellationToken = default)
        {
            AddedProduct = product;

            return Task.CompletedTask;
        }

        public Task<Product?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<Product?>(null);
        }
    }

    private sealed class FakeCategoryRepository : ICategoryRepository
    {
        public bool CategoryExists { get; init; }

        public int ExistsCallCount { get; private set; }

        public Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            ExistsCallCount++;

            return Task.FromResult(CategoryExists);
        }

        public Task<IReadOnlyList<Category>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Category>>(
                Array.Empty<Category>());
        }
    }
}
