namespace MercadoMultiverso.Orders.Application.Abstractions.Catalog;
public sealed record CatalogProduct(
    Guid Id,
    string Name,
    decimal Price,
    string Currency,
    bool IsActive);
