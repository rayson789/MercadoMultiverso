using MercadoMultiverso.Catalog.Api.Authorization;
using MercadoMultiverso.Catalog.Api.Contracts.Products;
using MercadoMultiverso.Catalog.Application.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace MercadoMultiverso.Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createProductHandler;
    private readonly GetProductByIdHandler _getProductByIdHandler;
    private readonly GetProductsHandler _getProductsHandler;

    public ProductsController(
       CreateProductHandler createProductHandler,
       GetProductByIdHandler getProductByIdHandler,
       GetProductsHandler getProductsHandler)
    {
        _createProductHandler = createProductHandler;
        _getProductByIdHandler = getProductByIdHandler;
        _getProductsHandler = getProductsHandler;
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.ManageCatalog)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.CategoryId,
            request.Price,
            request.Currency);

        var result = await _createProductHandler.HandleAsync(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);

        var result = await _getProductByIdHandler.HandleAsync(
            query,
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetProductsRequest request, CancellationToken cancellationToken)
    {
        var query = new GetProductsQuery(
            request.Page,
            request.PageSize,
            request.Search,
            request.CategoryId);

        var result = await _getProductsHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

}
