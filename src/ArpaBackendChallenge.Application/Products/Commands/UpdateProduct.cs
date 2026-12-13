using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.Products.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Products.Commands;

// Command payload for updating an existing product.
public record UpdateProduct(
    int Id,
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId) : IRequest<ProductResponse>;

// Validates route and body parameters before executing the update.
public class UpdateProductValidator : AbstractValidator<UpdateProduct>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(512);
        RuleFor(x => x.CodeName)
            .NotEmpty()
            .MaximumLength(512);
        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description)
            .NotNull()            
            .MaximumLength(2048);
        RuleFor(x => x.Tags)
            .NotNull();
        RuleForEach(x => x.Tags)
            .NotEmpty();
        RuleFor(x => x.ProductTypeId)            
            .GreaterThan(0);
    }
}
public class UpdateProductHandler(IApplicationDbContext context, TimeProvider timeProvider) : IRequestHandler<UpdateProduct, ProductResponse>
{
    public async Task<ProductResponse> Handle(UpdateProduct request, CancellationToken cancellationToken)
    {        
        // Load the tracked entity so EF Core detects changes automatically.
        var product = await context.Products            
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);
        
        // Ensure the target ProductType exists before reassigning it.
        var productType = await context.ProductTypes
            .AsNoTracking()
            .Where(x => x.Id == request.ProductTypeId)
            .Select(x => new { x.Id, x.DisplayName })
            .FirstOrDefaultAsync(cancellationToken) 
            ?? throw new NotFoundException(nameof(ProductType), request.ProductTypeId);

        product.Update(
            request.DisplayName,
            request.CodeName,
            request.Price,
            request.Description,
            request.Tags,
            request.ProductTypeId,
            timeProvider.GetUtcNow());
        
        await context.SaveChangesAsync(cancellationToken);
        
        return ProductResponse.FromEntity(product, productType.DisplayName);
    }
}