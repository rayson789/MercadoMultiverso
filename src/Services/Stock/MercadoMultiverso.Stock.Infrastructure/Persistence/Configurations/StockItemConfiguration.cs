using MercadoMultiverso.Stock.Domain.Stocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MercadoMultiverso.Stock.Infrastructure.Persistence.Configurations;

public sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems");

        builder.HasKey(stock => stock.ProductId);

        builder.Property(stock => stock.AvailableQuantity)
            .IsRequired();

        builder.Property(stock => stock.ReservedQuantity)
            .IsRequired();
    }
}