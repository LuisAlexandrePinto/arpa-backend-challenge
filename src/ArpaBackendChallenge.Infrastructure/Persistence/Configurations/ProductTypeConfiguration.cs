using ArpaBackendChallenge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArpaBackendChallenge.Infrastructure.Persistence.Configurations;

// Configures database table schema and foreign key behavior for ProductType.
public class ProductTypeConfiguration : IEntityTypeConfiguration<ProductType>
{
    public void Configure(EntityTypeBuilder<ProductType> builder)
    {
       builder.ToTable("ProductTypes");
       builder.HasKey(p => p.Id);
       builder.Property(p => p.DisplayName)
              .IsRequired()
              .HasMaxLength(512);
       builder.Property(p => p.CodeName)
              .IsRequired()
              .HasMaxLength(512);
       builder.Property(p => p.CreationDateTime)
              .IsRequired();
       builder.Property(p => p.LastUpdateDateTime)
              .IsRequired();
       // Prevent deleting a ProductType at the database level if any Product still references it.
       builder.HasMany(p => p.Products)
              .WithOne(p => p.ProductType)
              .HasForeignKey(p => p.ProductTypeId)
              .OnDelete(DeleteBehavior.Restrict);
    }
}
