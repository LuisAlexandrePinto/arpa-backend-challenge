using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.ProductTypes.Commands;

// Command payload for updating an existing product type.
public record UpdateProductType(int Id, string DisplayName, string CodeName) : IRequest<ProductTypeResponse>;

// Validates route ID and updated string fields.
public class UpdateProductTypeValidator : AbstractValidator<UpdateProductType>
{
    public UpdateProductTypeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
        RuleFor(x => x.DisplayName)            
            .NotEmpty()
            .MaximumLength(512);
        
        RuleFor(x => x.CodeName)            
            .NotEmpty()
            .MaximumLength(512);
    }
}

public class UpdateProductTypeHandler(IApplicationDbContext context, TimeProvider timeProvider) : IRequestHandler<UpdateProductType, ProductTypeResponse>
{
    public async Task<ProductTypeResponse> Handle(UpdateProductType request, CancellationToken cancellationToken)
    {

        // Load the tracked entity so EF Core automatically persists modified properties.
        var productType = await context.ProductTypes
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) 
            ?? throw new NotFoundException(nameof(ProductType), request.Id);

        productType.Update(request.DisplayName, request.CodeName, timeProvider.GetUtcNow());
        
        await context.SaveChangesAsync(cancellationToken);

        return ProductTypeResponse.FromEntity(productType);
    }
}