using MercadoMultiverso.Orders.Api.Contracts.Orders;
using MercadoMultiverso.Orders.Application.Orders.CreateOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MercadoMultiverso.Orders.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public sealed class OrdersController : ControllerBase
{
    private readonly CreateOrderHandler _createOrderHandler;

    public OrdersController(
        CreateOrderHandler createOrderHandler)
    {
        _createOrderHandler = createOrderHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var command =
            new CreateOrderCommand(
                request.Items
                    .Select(item =>
                        new CreateOrderItemCommand(
                            item.ProductId,
                            item.Quantity))
                    .ToList());

        var result =
            await _createOrderHandler.HandleAsync(
                command,
                cancellationToken);

        return Created(
            $"/api/orders/{result.Id}",
            result);
    }
}
