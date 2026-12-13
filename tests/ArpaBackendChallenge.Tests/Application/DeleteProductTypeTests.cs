using ArpaBackendChallenge.Application.ProductTypes.Commands;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;
using ArpaBackendChallenge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Tests.Application;

public class DeleteProductTypeTests
{
    // Creates an isolated in-memory database instance per test.
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Handle_WhenProductTypeHasAssociatedProducts_ShouldThrowConflictException()
    {
        await using var context = CreateInMemoryContext();
        var now = DateTimeOffset.UtcNow;

        var productType = new ProductType(" Juices ", " fruitjuice", now);
        context.ProductTypes.Add(productType);
        await context.SaveChangesAsync();

        context.Products.Add(new Product(
            " Compal Orange Juice",
            " CPAL-6000 ",
            01.75m,
            "Orange juice made with real oranges from Algarve.",
            ["food", "drinks", "sweets"],
            productType.Id,
            now));
        await context.SaveChangesAsync();

        // Attempting to delete a ProductType that still has linked products must throw ConflictException.
        var handler = new DeleteProductTypeHandler(context);
        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.Handle(new DeleteProductType(productType.Id), CancellationToken.None));
    }
    [Fact]
    public async Task Handle_WhenProductTypeHasNoProducts_ShouldDeleteSuccessfully()
    {
        await using var context = CreateInMemoryContext();
        var now = DateTimeOffset.UtcNow;
        var productType = new ProductType(" Lollypops ", " sugaronstick", now);
        context.ProductTypes.Add(productType);
        await context.SaveChangesAsync();

        var handler = new DeleteProductTypeHandler(context);
        await handler.Handle(new DeleteProductType(productType.Id), CancellationToken.None);
        Assert.Empty(context.ProductTypes);
    }
}
