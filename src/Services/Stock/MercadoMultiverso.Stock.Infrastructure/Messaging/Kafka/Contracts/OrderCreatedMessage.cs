namespace MercadoMultiverso.Stock.Infrastructure.Messaging.kafka.Contracts;

public sealed record OrderCreatedMessage(
    Guid OrderId,
    string CustomerId,
    decimal Total,
    string Currency,
    DateTime CreatedAtUtc,
    IReadOnlyList<OrderCreatedItemMessage> Items);

public sealed record OrderCreatedItemMessage(
    Guid ProductId,
    int Quantity);