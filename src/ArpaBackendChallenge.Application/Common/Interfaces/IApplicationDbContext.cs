using ArpaBackendChallenge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Common.Interfaces;

// Abstraction over the EF Core DbContext so the Application layer stays decoupled from Infrastructure.
public interface IApplicationDbContext
{
    DbSet<ProductType> ProductTypes { get; }
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
