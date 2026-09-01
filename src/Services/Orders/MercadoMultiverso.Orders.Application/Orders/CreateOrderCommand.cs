namespace MercadoMultiverso.Orders.Application.Orders;

public sealed record CreateOrderCommand(IReadOnlyList<CreateOrderItemCommand> Items);

public sealed record CreateOrderItemCommand(Guid ProductId, int Quantity);
