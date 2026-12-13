using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;

namespace ArpaBackendChallenge.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateProduct()
    {
        var tags = new List<string>{"food", "sweets", "dryproducts"};
        var now = DateTimeOffset.UtcNow;

        // Verify that valid inputs are accepted and leading/trailing spaces are trimmed.
        Product product = new(
            " Milka Chocolate Chip Cookies",
            " MKCKS-1000    ",
            02.50m,
            "Cookies with chocolate chips on it.",
            tags,
            1,
            now);
        Assert.Equal("Milka Chocolate Chip Cookies", product.DisplayName);
        Assert.Equal("MKCKS-1000", product.CodeName);
        Assert.Equal(02.50m, product.Price);
        Assert.Equal("Cookies with chocolate chips on it.", product.Description);
        Assert.Equal(3, product.Tags.Count);
        Assert.Equal("food", product.Tags[0]);
        Assert.Equal(tags, product.Tags);
        Assert.Equal(1, product.ProductTypeId);
    }
    [Fact]
    public void Constructor_WithNegativePrice_ShouldThrowDomainException()
    {
        var tags = new List<string>{"food", "sweets", "dryproducts"};
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<DomainException>(() =>new Product(
            " Milka Chocolate Chip Cookies",
            " MKCKS-1000    ",
            -1m,
            "Cookies with chocolate chips on it.",
            tags,
            1,
            now)
        );        
    }
    [Fact]
    public void Constructor_WithEmptyTag_ShouldThrowDomainException()
    {
        var tags = new List<string>{"food", "sweets", " "};
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<DomainException>(() =>new Product(
            " Milka Chocolate Chip Cookies",
            " MKCKS-1000    ",
            10m,
            "Cookies with chocolate chips on it.",
            tags,
            1,
            now)
        );        
    }
}
