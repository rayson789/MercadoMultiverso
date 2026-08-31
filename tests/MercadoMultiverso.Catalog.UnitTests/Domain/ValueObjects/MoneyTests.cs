using MercadoMultiverso.Catalog.Domain.ValueObjects;

namespace MercadoMultiverso.Catalog.UnitTests.Domain.ValueObjects;

public sealed class MoneyTests
{
    [Fact]
    public void Constructor_ShouldCreateMoney_WhenValuesAreValid()
    {
        // Arrange
        const decimal amount = 100m;
        const string currency = "BRL";

        // Act
        var money = new Money(amount, currency);

        // Assert
        Assert.Equal(amount, money.Amount);
        Assert.Equal(currency, money.Currency);
    }

    [Fact]
    public void Constructor_ShouldNormalizeCurrency()
    {
        // Arrange
        const string currency = " brl ";

        // Act
        var money = new Money(100m, currency);

        // Assert
        Assert.Equal("BRL", money.Currency);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenAmountIsNegative()
    {
        // Arrange
        const decimal amount = -1m;

        // Act
        var action = () => new Money(amount, "BRL");

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("BR")]
    [InlineData("BRLL")]
    public void Constructor_ShouldThrow_WhenCurrencyIsInvalid(string currency)
    {
        var action = () => new Money(100m, currency);

        Assert.Throws<ArgumentException>(action);
    }
}
