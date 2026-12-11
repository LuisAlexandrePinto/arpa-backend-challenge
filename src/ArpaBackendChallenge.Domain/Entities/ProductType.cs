using ArpaBackendChallenge.Domain.Common;
using ArpaBackendChallenge.Domain.Exceptions;

namespace ArpaBackendChallenge.Domain.Entities;

public class ProductType : AuditableEntitty
{
    public string DisplayName { get; private set; } = string.Empty;
    public string CodeName { get; private set; } = string.Empty;
    private readonly List<Product> products = [];
    public IReadOnlyCollection<Product> Products => products.AsReadOnly();
    public ProductType() { }
    public ProductType(string displayName, string codeName, DateTimeOffset creationTime)
    {
        SetDetails(displayName, codeName);
        SetAuditOnCreate(creationTime);

    }    
    public void Update(string displayName, string codeName, DateTimeOffset creationTime)
    {
        SetDetails(displayName, codeName);
        SetAuditOnUpdate(creationTime);
    }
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