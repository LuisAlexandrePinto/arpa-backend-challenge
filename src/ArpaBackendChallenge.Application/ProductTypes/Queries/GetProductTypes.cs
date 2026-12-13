using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.ProductTypes.Queries;

// Query to list all product types sorted alphabetically.
public record GetProductTypes : IRequest<IReadOnlyList<ProductTypeResponse>>;

public class GetProductTypesHandler(IApplicationDbContext context) : IRequestHandler<GetProductTypes, IReadOnlyList<ProductTypeResponse>>
{
    public async Task<IReadOnlyList<ProductTypeResponse>> Handle(GetProductTypes request, CancellationToken cancellationToken)
    {
        return await context.ProductTypes
            .AsNoTracking()
            .OrderBy(p => p.DisplayName)
            .Select(p => new ProductTypeResponse(
                p.Id,
                p.DisplayName,
                p.CodeName,
                p.CreationDateTime,
                p.LastUpdateDateTime))
            .ToListAsync(cancellationToken);
    }
}
