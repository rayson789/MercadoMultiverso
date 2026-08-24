namespace MercadoMultiverso.Catalog.Application.Products;

public sealed record CreateProductResult(
    Guid Id,
    string Name,
    decimal Price,
    string Currency);
