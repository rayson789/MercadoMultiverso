namespace MercadoMultiverso.Orders.Domain.Orders;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; private set; }
    public string CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }

    public string? Currency { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<OrderItem> Items =>
        _items.AsReadOnly();

    public decimal Total =>
        _items.Sum(item => item.Total);

    private Order()
    {
        CustomerId = null!;
    }

    public Order(string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException(
                "Customer is required.",
                nameof(customerId));

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddItem(
        Guid productId,
        string productName,
        decimal unitPrice,
        string currency,
        int quantity)
    {
        var existingItem =
            _items.FirstOrDefault(
                item => item.ProductId == productId);

        if (existingItem is not null)
        {
            throw new InvalidOperationException(
                "Product is already in the order.");
        }

        var normalizedCurrency =
            currency.Trim().ToUpperInvariant();

        if (Currency is null)
        {
            Currency = normalizedCurrency;
        }
        else if (!string.Equals(
                     Currency,
                     normalizedCurrency,
                     StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "All order items must use the same currency.");
        }

        var item = new OrderItem(
            productId,
            productName,
            unitPrice,
            normalizedCurrency,
            quantity);

        _items.Add(item);
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
            return;

        if (Status == OrderStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "A confirmed order cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }
}