using ArpaBackendChallenge.Domain.Entities;
using ArpaBackendChallenge.Domain.Exceptions;


namespace ArpaBackendChallenge.Tests.Domain;

public class ProductTypeTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldTrimAndSetAuditDates()
    {
        var now = new DateTimeOffset(2026, 05, 23, 10, 0 , 0, TimeSpan.Zero);
        var entity = new ProductType(" Cookies ", " cookies ", now);
        Assert.Equal("Cookies", entity.DisplayName);
        Assert.Equal("cookies", entity.CodeName);
        Assert.Equal(now, entity.CreationDateTime);
        Assert.Equal(now, entity.LastUpdateDateTime);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithDisplayName_ShouldThrowDomainException(string displayName)
    {
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<DomainException>(() => new ProductType(displayName, "cookies", now));
    }

    [Fact]
    public void Update_ShouldModifyFieldsAndOnlyLastUpdateDateTime()
    {
        var created = new DateTimeOffset(2026, 05, 23, 10, 0, 0, TimeSpan.Zero);
        var updated = created.AddHours(2);        
        var entity = new ProductType(" Cookies", " Chocolate cookies", created);
        
        // Verify CreationDateTime stays unchanged while LastUpdateDateTime reflects the update.
        entity.Update(" Chocolate Cookies", " Chocolate Chip cookies", updated);
        
        Assert.Equal("Chocolate Cookies", entity.DisplayName);
        Assert.Equal("Chocolate Chip cookies", entity.CodeName);
        Assert.Equal(created, entity.CreationDateTime);
        Assert.Equal(updated, entity.LastUpdateDateTime);
    }
}
