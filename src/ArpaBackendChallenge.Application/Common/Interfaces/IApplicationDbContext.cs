using ArpaBackendChallenge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<ProductType> ProductTypes { get; }
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
