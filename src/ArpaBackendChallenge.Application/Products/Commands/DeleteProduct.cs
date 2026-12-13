using ArpaBackendChallenge.Application.Common.Interfaces;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Products.Commands;

// Command to delete a product by its identifier.
public record DeleteProduct(int Id) : IRequest;
public class DeleteProductValidator : AbstractValidator<DeleteProduct>
{
    public DeleteProductValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}
public class DeleteProductHandler(IApplicationDbContext context) : IRequestHandler<DeleteProduct>
{
    public async Task Handle(DeleteProduct request, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) 
            ?? throw new NotFoundException(nameof(Product), request.Id);
        
        context.Products.Remove(product);
        await context.SaveChangesAsync(cancellationToken);
    }
}
