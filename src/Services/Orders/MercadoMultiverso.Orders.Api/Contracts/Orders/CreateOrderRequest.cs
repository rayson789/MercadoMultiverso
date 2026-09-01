using System.ComponentModel.DataAnnotations;

namespace MercadoMultiverso.Orders.Api.Contracts.Orders;

public sealed class CreateOrderRequest
{
    [Required]
    [MinLength(1)]
    public IReadOnlyList<CreateOrderItemRequest> Items { get; init; } = [];
}