namespace MercadoMultiverso.Catalog.Application.Products;

public sealed record GetProductsResult(
    Guid Id,
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string Currency,
    bool IsActive,
    DateTime CreatedAtUtc);