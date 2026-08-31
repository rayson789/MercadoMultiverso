using MercadoMultiverso.Catalog.Domain.Products;
using MercadoMultiverso.Catalog.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace MercadoMultiverso.Catalog.Api.Contracts.Products;
public sealed record CreateProductRequest(
    [Required]
    [MaxLength(Product.MaxNameLength)]
    string Name,

    [Required]
    [MaxLength(Product.MaxDescriptionLength)]
    string Description,

    Guid CategoryId,

    [Range(0, double.MaxValue)]
    decimal Price,

    [Required]
    [StringLength(Money.CurrencyLength, MinimumLength = Money.CurrencyLength)]
    string Currency);