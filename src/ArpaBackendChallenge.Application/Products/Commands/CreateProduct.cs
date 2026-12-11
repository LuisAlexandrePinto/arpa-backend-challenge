using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.Products.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Products.Commands;

public record CreateProduct(
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId) : IRequest<ProductResponse>;
public class CreateProductValidator : AbstractValidator<CreateProduct>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(512);
        RuleFor(x => x.CodeName)
            .NotEmpty()
            .MaximumLength(512);
        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description)
            .NotEmpty()            
            .MaximumLength(2048);
        RuleFor(x => x.Tags)
            .NotNull();
        RuleFor(x => x.ProductTypeId)            
            .GreaterThan(0);
    }
}
public class CreateProductHandler(IApplicationDbContext context, TimeProvider timeProvider) : IRequestHandler<CreateProduct, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProduct request, CancellationToken cancellationToken)
    {
        var productType = await context.ProductTypes
            .AsNoTracking()
            .Where(x => x.Id == request.ProductTypeId)
            .Select(x => new { x.Id, x.DisplayName })
            .FirstOrDefaultAsync(cancellationToken) 
            ?? throw new NotFoundException(nameof(ProductType), request.ProductTypeId);
        
        var product = new Product(
            request.DisplayName,
            request.CodeName,
            request.Price,
            request.Description,
            request.Tags,
            request.ProductTypeId,
            timeProvider.GetUtcNow());

        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);
        
        return ProductResponse.FromEntity(product, productType.DisplayName);
    }
}
