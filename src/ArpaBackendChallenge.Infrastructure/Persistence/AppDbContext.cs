using System.Reflection;
using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<ProductType> ProductTypes => Set<ProductType>();
    public DbSet<Product> Products => Set<Product>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
