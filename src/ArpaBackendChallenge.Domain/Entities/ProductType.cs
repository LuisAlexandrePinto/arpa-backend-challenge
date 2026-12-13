using ArpaBackendChallenge.Domain.Common;
using ArpaBackendChallenge.Domain.Exceptions;

namespace ArpaBackendChallenge.Domain.Entities;

public class ProductType : AuditableEntitty
{
    #region Properties
    public string DisplayName { get; private set; } = string.Empty;
    public string CodeName { get; private set; } = string.Empty;
    // Navigation Property (read-only to protect domain encapsulation).
    private readonly List<Product> products = [];
    public IReadOnlyCollection<Product> Products => products.AsReadOnly();
    #endregion
    // Parameterless constructor required by Entity Framework Core.
    public ProductType() { }
    public ProductType(string displayName, string codeName, DateTimeOffset creationTime)
    {
        SetDetails(displayName, codeName);
        SetAuditOnCreate(creationTime);

    }    
    // Updates the ProductType's fields and refreshes LastUpdateDateTime.
    public void Update(string displayName, string codeName, DateTimeOffset creationTime)
    {
        SetDetails(displayName, codeName);
        SetAuditOnUpdate(creationTime);
    }
    // Assigns values to ProductType's fields but runs checks before and regulates string values.
    private void SetDetails(string displayName, string codeName)
    {
        if(string.IsNullOrWhiteSpace(displayName) || displayName.Length > 512)
        {
            throw new DomainException("DisplayName must be between 1 and 512 characters.");
        }
        if(string.IsNullOrWhiteSpace(codeName) || codeName.Length > 512)
        {
            throw new DomainException("DisplayName must be between 1 and 512 characters.");
        }
        //To avoid duplicated product types
        DisplayName = displayName.Trim();
        CodeName = codeName.Trim();
    }
}