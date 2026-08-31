using MercadoMultiverso.Catalog.Application.Categories;
using Microsoft.AspNetCore.Mvc;

namespace MercadoMultiverso.Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CategoriesController : ControllerBase
{
    private readonly GetCategoriesHandler _getCategoriesHandler;

    public CategoriesController(GetCategoriesHandler getCategoriesHandler)
    {
        _getCategoriesHandler = getCategoriesHandler;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _getCategoriesHandler.HandleAsync(cancellationToken);

        return Ok(result);
    }

}
