using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.Common.Models;
using ArpaBackendChallenge.Application.Products.DTOs;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Products.Queries;

public record GetProducts(string? Name = null, int PageNumber = 1, int PageSize = 10) : IRequest<PaginatedList<ProductResponse>>;
public class GetProductsValidator : AbstractValidator<GetProducts>
{
    public GetProductsValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);
    }
}

public class GetProductsHandler(IApplicationDbContext context) : IRequestHandler<GetProducts, PaginatedList<ProductResponse>>
{
    public async Task<PaginatedList<ProductResponse>> Handle(GetProducts request, CancellationToken cancellationToken)
    {
        var query = context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var term = request.Name.Trim().ToLower();
            query = query.Where(p => p.DisplayName.ToLower().Contains(term));
        }

        var projectedQuery = query
            .OrderBy(p => p.DisplayName)
            .ThenBy(p => p.Id)
            .Select(p => new ProductResponse(
                p.Id,
                p.DisplayName,
                p.CodeName,
                p.Price,
                p.Description,
                p.Tags,
                p.ProductTypeId,
                p.ProductType.DisplayName,
                p.CreationDateTime,
                p.LastUpdateDateTime
            ));

        return await PaginatedList<ProductResponse>.CreateAsync(
            projectedQuery, 
            request.PageNumber, 
            request.PageSize, 
            cancellationToken);
    }
}