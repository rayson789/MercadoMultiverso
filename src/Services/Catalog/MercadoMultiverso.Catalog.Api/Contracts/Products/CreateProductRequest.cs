namespace MercadoMultiverso.Catalog.Api.Contracts.Products;
public sealed record CreateProductRequest(
    string Name,
    string Description,
    Guid CategoryId,
    decimal Price,
    string Currency);