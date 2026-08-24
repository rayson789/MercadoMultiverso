using MercadoMultiverso.Catalog.Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MercadoMultiverso.Catalog.Infrastructure.Persistence.Configurations;
public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasData(
    new
    {
        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        Name = "Interdimensional Vehicles",
        IsActive = true,
        CreatedAtUtc = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
        Name = "Improbable Construction",
        IsActive = true,
        CreatedAtUtc = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
        Name = "Questionable Furniture",
        IsActive = true,
        CreatedAtUtc = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc)
    },
    new
    {
        Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
        Name = "Conceptual Foods",
        IsActive = true,
        CreatedAtUtc = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc)
    });
    }
}