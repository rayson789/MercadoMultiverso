using MercadoMultiverso.Catalog.Domain.ValueObjects;

namespace MercadoMultiverso.Catalog.Domain.Products;

public sealed class Product
{
    public const int MaxNameLength = 200;
    public const int MaxDescriptionLength = 2000;

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Guid CategoryId { get; private set; }
    public Money Price { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Product() 
    {
        Name = null!;
        Description = null!;
        Price = null!;
    }

    public Product(string name, string description, Guid categoryId, Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        if (name.Length > MaxNameLength)
            throw new ArgumentException($"Product name cannot exceed {MaxNameLength} characters.", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Product description is required.", nameof(description));

        if (description.Length > MaxDescriptionLength)
            throw new ArgumentException($"Product description cannot exceed {MaxDescriptionLength} characters.", nameof(description));

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Product category is required", nameof(categoryId));

        ArgumentNullException.ThrowIfNull(price);

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CategoryId = categoryId;
        Price = price;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void ChangePrice(Money newPrice)
    {
        ArgumentNullException.ThrowIfNull(newPrice);

        Price = newPrice;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

}
