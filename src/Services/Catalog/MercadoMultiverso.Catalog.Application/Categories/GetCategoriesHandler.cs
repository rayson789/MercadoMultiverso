using MercadoMultiverso.Catalog.Application.Abstractions.Persistence;

namespace MercadoMultiverso.Catalog.Application.Categories;

public sealed class GetCategoriesHandler
{
    private readonly ICategoryRepository _categoryRepository;

    public GetCategoriesHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<GetCategoriesResult>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);

        return categories.Select(p => new GetCategoriesResult(
                p.Id,
                p.Name))
            .ToList();
    }

}
