using System;
using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.ProductTypes.Commands;

public record DeleteProductType(int Id) : IRequest;
public class DeleteProductTypeValidator : AbstractValidator<DeleteProductType>
{
    public DeleteProductTypeValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
public class DeleteProductTypeHandler(IApplicationDbContext context) : IRequestHandler<DeleteProductType>
{
    public async Task Handle(DeleteProductType request, CancellationToken cancellationToken)
    {
        var productTypeItem = await context.ProductTypes
            .Where(p => p.Id == request.Id)
            .Select(p =>
            new
            {
                ProductType = p,
                HasProductsConnected = p.Products.Any()
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(ProductType), request.Id);
                
        if (productTypeItem.HasProductsConnected)
        {
            throw new ConflictException($"ProductType with id '{request.Id}' cannot be deleted because it has associated products.");            
        }
        context.ProductTypes.Remove(productTypeItem.ProductType);
        await context.SaveChangesAsync(cancellationToken);
    }
}