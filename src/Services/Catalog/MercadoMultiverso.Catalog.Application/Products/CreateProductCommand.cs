namespace MercadoMultiverso.Catalog.Application.Products;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string Currency);