using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.Products.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Products.Queries;

// Query to retrieve a single product by ID.
public record GetProductById(int Id) : IRequest<ProductResponse>; 

// Guards against invalid id number.
public class GetProductByIdValidator : AbstractValidator<GetProductById>
{
    public GetProductByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}
public class GetProductByIdHandler(IApplicationDbContext context) : IRequestHandler<GetProductById, ProductResponse>
{
    public async Task<ProductResponse> Handle(GetProductById request, CancellationToken cancellationToken)
    {
        // Project directly into ProductResponse without change tracking for read performance.
        var product = await context.Products
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductResponse(p.Id,
                                             p.DisplayName,
                                             p.CodeName,
                                             p.Price,
                                             p.Description,
                                             p.Tags,
                                             p.ProductTypeId,
                                             p.ProductType.DisplayName,
                                             p.CreationDateTime,
                                             p.LastUpdateDateTime))
            .FirstOrDefaultAsync(cancellationToken);

            return product ?? throw new NotFoundException(nameof(Product), request.Id);
    }
}