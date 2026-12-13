using System.Reflection;
using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Infrastructure.Persistence;

// EF Core database context implementing the Application persistence contract.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<ProductType> ProductTypes => Set<ProductType>();
    public DbSet<Product> Products => Set<Product>();
    
    // Automatically load all IEntityTypeConfiguration classes in this assembly.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
