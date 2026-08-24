namespace MercadoMultiverso.Catalog.Domain.Categories;

public sealed class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required", nameof(name));

        Id = Guid.NewGuid();
        Name = name;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
