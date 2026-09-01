namespace MercadoMultiverso.Orders.Application.Orders;
public sealed record CreateOrderResult(
    Guid Id,
    string CustomerId,
    decimal Total,
    string Currency,
    string Status,
    DateTime CreatedAtUtc);
