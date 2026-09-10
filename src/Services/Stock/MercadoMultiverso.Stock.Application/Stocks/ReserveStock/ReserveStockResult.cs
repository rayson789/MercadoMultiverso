namespace MercadoMultiverso.Stock.Application.Stocks.ReserveStock;

public sealed record ReserveStockResult(Guid OrderId, bool Success, IReadOnlyList<StockReservationFailure> Failures);

public sealed record StockReservationFailure(Guid ProductId, int RequestedQuantity, int AvailableQuantity);