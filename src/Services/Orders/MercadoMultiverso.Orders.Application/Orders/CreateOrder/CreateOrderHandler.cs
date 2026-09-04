using MercadoMultiverso.Orders.Application.Abstractions.Catalog;
using MercadoMultiverso.Orders.Application.Abstractions.Identity;
using MercadoMultiverso.Orders.Application.Abstractions.Messaging;
using MercadoMultiverso.Orders.Application.Abstractions.Persistence;
using MercadoMultiverso.Orders.Application.Common.Exceptions;
using MercadoMultiverso.Orders.Application.Orders.Events;
using MercadoMultiverso.Orders.Domain.Orders;

namespace MercadoMultiverso.Orders.Application.Orders.CreateOrder;

public sealed class CreateOrderHandler
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICatalogService _catalogService;
    private readonly ICurrentUser _currentUser;
    private readonly IOutboxWriter _outboxWriter;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(
    IOrderRepository orderRepository,
    ICatalogService catalogService,
    ICurrentUser currentUser,
    IOutboxWriter outboxWriter,
    IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _catalogService = catalogService;
        _currentUser = currentUser;
        _outboxWriter = outboxWriter;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateOrderResult> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Items.Count == 0)
        {
            throw new ArgumentException(
                "Order must contain at least one item.",
                nameof(command));
        }

        var order = new Order(
            _currentUser.UserId);

        foreach (var item in command.Items)
        {
            var product =
                await _catalogService.GetProductByIdAsync(
                    item.ProductId,
                    cancellationToken);

            if (product is null)
            {
                throw new ProductNotFoundException(
                    item.ProductId);
            }

            if (!product.IsActive)
            {
                throw new ProductUnavailableException(
                    item.ProductId);
            }

            order.AddItem(
                product.Id,
                product.Name,
                product.Price,
                product.Currency,
                item.Quantity);
        }

        await _orderRepository.AddAsync(
            order,
            cancellationToken);

        var orderCreatedEvent =
            new OrderCreatedIntegrationEvent(
                order.Id,
                order.CustomerId,
                order.Total,
                order.Currency!,
                order.CreatedAtUtc,
                order.Items
                    .Select(item =>
                        new OrderCreatedItem(
                            item.ProductId,
                            item.Quantity))
                    .ToList());

        await _outboxWriter.AddAsync(
            orderCreatedEvent,
            order.CreatedAtUtc,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return new CreateOrderResult(
            order.Id,
            order.CustomerId,
            order.Total,
            order.Currency!,
            order.Status.ToString(),
            order.CreatedAtUtc);
    }
}