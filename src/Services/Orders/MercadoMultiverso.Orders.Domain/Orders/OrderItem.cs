namespace MercadoMultiverso.Orders.Domain.Orders;

public sealed class OrderItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string Currency { get; private set; }
    public int Quantity { get; private set; }

    public decimal Total =>
        UnitPrice * Quantity;

    private OrderItem()
    {
        ProductName = null!;
        Currency = null!;
    }

    internal OrderItem(Guid productId, string productName, decimal unitPrice, string currency, int quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product is required.",
                nameof(productId));

        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException(
                "Product name is required.",
                nameof(productName));

        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(
                nameof(unitPrice));

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Currency = currency;
        Quantity = quantity;
    }
}