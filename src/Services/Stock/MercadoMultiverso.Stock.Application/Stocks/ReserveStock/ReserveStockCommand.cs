namespace MercadoMultiverso.Stock.Application.Stocks.ReserveStock;

public sealed record ReserveStockCommand(Guid OrderId, IReadOnlyList<ReserveStockItemCommand> Items);

public sealed record ReserveStockItemCommand(Guid ProductId, int Quantity);