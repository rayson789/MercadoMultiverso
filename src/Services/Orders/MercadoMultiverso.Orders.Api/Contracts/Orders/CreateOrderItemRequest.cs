using System.ComponentModel.DataAnnotations;

namespace MercadoMultiverso.Orders.Api.Contracts.Orders;

public sealed class CreateOrderItemRequest
{
    public Guid ProductId { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }
}
