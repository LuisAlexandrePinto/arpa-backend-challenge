using ArpaBackendChallenge.Application.Products.Queries;
using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Tests.Application;

public class GetProductsTests
{
    private static AppDbContext CreateInMemoryContext(DbContextOptions<AppDbContext> options) => new(options);
    
    [Fact]
    public async Task Handle_ShouldFilterByNamePaginationAndIncludeProductTypeName()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        
        await using var context = CreateInMemoryContext(options);
        var now = DateTimeOffset.UtcNow;

        var type = new ProductType(" Meat ", " stake ", now);
        context.ProductTypes.Add(type);
        await context.SaveChangesAsync();

        context.Products.AddRange(
            new Product("Pork tenderloin", "PorkMeat", 02.50m, "Tenderloin of pork ideal for frying.", ["food","meat","protein"], type.Id, now),
            new Product("BlackPork tenderloin", "Black PorkMeat", 04.50m, "Tenderloin of black pork ideal for frying and to the oven.", ["food","meat","protein"], type.Id, now),
            new Product("Pork cutlets", "PorkMeat", 03.50m, "Pork cutlets ideal for frying and to eat with bread.", ["food","meat","protein"], type.Id, now)
        );
        await context.SaveChangesAsync();

        // Query products matching "tenderloin" and verify pagination metadata and resolved ProductTypeName.
        var handler = new GetProductsHandler(context);
        var result = await handler.Handle(new GetProducts(Name: "tenderloin", PageNumber: 1, PageSize: 10), CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("BlackPork tenderloin", result.Items.First().DisplayName);
        Assert.Equal("Meat", result.Items.First().ProductTypeName);
    }
}
