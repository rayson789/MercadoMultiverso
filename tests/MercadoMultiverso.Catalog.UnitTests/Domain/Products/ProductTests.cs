using MercadoMultiverso.Catalog.Domain.Products;
using MercadoMultiverso.Catalog.Domain.ValueObjects;

namespace MercadoMultiverso.Catalog.UnitTests.Domain.Products;

public sealed class ProductTests
{
    [Fact]
    public void Constructor_ShouldCreateActiveProduct_WhenValuesAreValid()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var price = new Money(299.90m, "BRL");

        // Act
        var product = new Product(
            "Galinha Interdimensional",
            "Transporte interdimensional de alta confiabilidade.",
            categoryId,
            price);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Galinha Interdimensional", product.Name);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal(price, product.Price);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Deactivate_ShouldDeactivateProduct()
    {
        // Arrange
        var product = CreateProduct();

        // Act
        product.Deactivate();

        // Assert
        Assert.False(product.IsActive);
    }

    [Fact]
    public void Activate_ShouldActivateProduct()
    {
        var product = CreateProduct();

        product.Deactivate();

        product.Activate();

        Assert.True(product.IsActive);
    }

    private static Product CreateProduct()
    {
        return new Product(
            "Galinha Interdimensional",
            "Transporte interdimensional.",
            Guid.NewGuid(),
            new Money(299.90m, "BRL"));
    }

    [Fact]
    public void ChangePrice_ShouldReplaceCurrentPrice()
    {
        // Arrange
        var product = CreateProduct();

        var newPrice = new Money(
            499.90m,
            "BRL");

        // Act
        product.ChangePrice(newPrice);

        // Assert
        Assert.Equal(newPrice, product.Price);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrow_WhenNameIsInvalid(string name)
    {
        var action = () => new Product(
            name,
            "Descrição",
            Guid.NewGuid(),
            new Money(100m, "BRL"));

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenNameExceedsMaximumLength()
    {
        var name = new string(
            'A',
            Product.MaxNameLength + 1);

        var action = () => new Product(
            name,
            "Descrição",
            Guid.NewGuid(),
            new Money(100m, "BRL"));

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenCategoryIdIsEmpty()
    {
        var action = () => new Product(
            "Produto",
            "Descrição",
            Guid.Empty,
            new Money(100m, "BRL"));

        Assert.Throws<ArgumentException>(action);
    }
}
