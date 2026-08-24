namespace MercadoMultiverso.Catalog.Application.Products;

public sealed record GetProductByIdResult(
    Guid Id,
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string Currency,
    bool IsActive,
    DateTime CreatedAtUtc);
