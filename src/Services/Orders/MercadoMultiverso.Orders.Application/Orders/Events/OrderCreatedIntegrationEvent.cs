namespace MercadoMultiverso.Orders.Application.Orders.Events;

public sealed record OrderCreatedIntegrationEvent(
    Guid OrderId,
    string CustomerId,
    decimal Total,
    string Currency,
    DateTime CreatedAtUtc,
    IReadOnlyList<OrderCreatedItem> Items);

public sealed record OrderCreatedItem(
    Guid ProductId,
    int Quantity);
