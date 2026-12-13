using ArpaBackendChallenge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArpaBackendChallenge.Infrastructure.Persistence.Configurations;

// Configures database table schema, column constraints, and indexes for Product.
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.DisplayName)
               .IsRequired()
               .HasMaxLength(512);
        builder.Property(p => p.CodeName)
               .IsRequired()
               .HasMaxLength(512);
        builder.Property(p => p.Price)
               .IsRequired()
               .HasPrecision(18,2);
        builder.Property(p => p.Description)
               .IsRequired()
               .HasMaxLength(2048);
        builder.Property(p => p.Tags)
               .IsRequired();
        builder.Property(p => p.CreationDateTime)
               .IsRequired();
        builder.Property(p => p.LastUpdateDateTime)
               .IsRequired();
        builder.HasIndex(p => p.DisplayName);
        builder.HasIndex(p => p.ProductTypeId);
    }
}
