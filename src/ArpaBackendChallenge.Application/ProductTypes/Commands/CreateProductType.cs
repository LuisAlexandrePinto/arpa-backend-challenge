using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ArpaBackendChallenge.Application.ProductTypes.Commands;

// Command payload for creating a new product type.
public record CreateProductType(string DisplayName, string CodeName) : IRequest<ProductTypeResponse>;

// Validates incoming fields before reaching the command handler.
public class CreateProductTypeValidator : AbstractValidator<CreateProductType>
{
    public CreateProductTypeValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(512);

        RuleFor(x => x.CodeName)
            .NotEmpty()
            .MaximumLength(512);
    }
}

public class CreateProductTypeHandler(IApplicationDbContext context, TimeProvider timeProvider) : IRequestHandler<CreateProductType, ProductTypeResponse>
{
    public async Task<ProductTypeResponse> Handle(CreateProductType request, CancellationToken cancellationToken)
    {           
            var newProductType = new ProductType(
                request.DisplayName,
                request.CodeName,
                timeProvider.GetUtcNow());
            context.ProductTypes.Add(newProductType);
            await context.SaveChangesAsync(cancellationToken);
            return ProductTypeResponse.FromEntity(newProductType);        
    }
}
