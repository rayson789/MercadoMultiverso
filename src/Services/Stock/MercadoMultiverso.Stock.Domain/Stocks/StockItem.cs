namespace MercadoMultiverso.Stock.Domain.Stocks;

public sealed class StockItem
{
    public Guid ProductId { get; private set; }

    public int AvailableQuantity { get; private set; }

    public int ReservedQuantity { get; private set; }

    private StockItem()
    {
    }

    public StockItem(Guid productId, int availableQuantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product is required.",
                nameof(productId));
        }

        if (availableQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(availableQuantity),
                "Available quantity cannot be negative.");
        }

        ProductId = productId;
        AvailableQuantity = availableQuantity;
        ReservedQuantity = 0;
    }

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");
        }

        if (AvailableQuantity < quantity)
        {
            throw new InvalidOperationException(
                "Insufficient stock.");
        }

        AvailableQuantity -= quantity;
        ReservedQuantity += quantity;
    }

    public void Release(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero.");
        }

        if (ReservedQuantity < quantity)
        {
            throw new InvalidOperationException(
                "Cannot release more stock than is reserved.");
        }

        ReservedQuantity -= quantity;
        AvailableQuantity += quantity;
    }
}