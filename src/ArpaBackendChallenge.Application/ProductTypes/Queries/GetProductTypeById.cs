using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.ProductTypes.Queries;

// Query to retrieve a single product type by ID.
public record GetProductTypeById(int Id) : IRequest<ProductTypeResponse>;

public class GetProductTypeHandler(IApplicationDbContext context) : IRequestHandler<GetProductTypeById, ProductTypeResponse>
{
    public async Task<ProductTypeResponse> Handle(GetProductTypeById request, CancellationToken cancellationToken)
    {
        // Project directly into the response DTO without change tracking.
        var productType = await context.ProductTypes
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductTypeResponse(
                p.Id,
                p.DisplayName,
                p.CodeName,
                p.CreationDateTime,
                p.LastUpdateDateTime))
            .FirstOrDefaultAsync(cancellationToken);

        return productType ?? throw new NotFoundException(nameof(ProductType), request.Id);        
    }
}
