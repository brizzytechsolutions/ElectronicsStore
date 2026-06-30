using ElectronicsStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicsStore.Infrastructure.Data.Configurations;

public class BasketConfiguration : IEntityTypeConfiguration<Basket>
{
    public void Configure(EntityTypeBuilder<Basket> builder)
    {
        builder.ToTable("Baskets");
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.CustomerId).IsUnique();
        builder.HasOne(b => b.Customer)
            .WithOne(c => c.Basket)
            .HasForeignKey<Basket>(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
