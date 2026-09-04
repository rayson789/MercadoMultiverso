namespace MercadoMultiverso.Orders.Application.Orders.CreateOrder;
public sealed record CreateOrderResult(
    Guid Id,
    string CustomerId,
    decimal Total,
    string Currency,
    string Status,
    DateTime CreatedAtUtc);
