namespace MercadoMultiverso.Catalog.Application.Common.Exceptions;

public sealed class CategoryNotFoundException : Exception
{
    public CategoryNotFoundException(Guid categoryId) : base($"Category '{categoryId}' was not found.")
    {
    }
}