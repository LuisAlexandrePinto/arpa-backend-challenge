using ArpaBackendChallenge.Domain.Common;
using ArpaBackendChallenge.Domain.Exceptions;

namespace ArpaBackendChallenge.Domain.Entities;
public class Product : AuditableEntitty
{
    #region Properties
    public string DisplayName { get; private set; } = string.Empty;    
    public string CodeName { get; private set; } = string.Empty;
    public decimal Price {get; private  set; }
    public string Description { get; private set; } = string.Empty;
    public List<string> Tags {get; private set; } = [];
    public int ProductTypeId { get; private set; }
    public ProductType ProductType { get; private set; } = null!;    
    #endregion    
    // Parameterless constructor required by Entity Framework Core.
    public Product() { }
    
    public Product(string displayName,
                   string codeName,
                   decimal price,                   
                   string description,
                   IEnumerable<string> tags,
                   int productTypeId,                   
                   DateTimeOffset creationTime)
    {
        SetDetails(displayName, price, codeName, description, tags, productTypeId);
        SetAuditOnCreate(creationTime);
    }
    #region Methods
    // Updates the product's fields and refreshes LastUpdateDateTime.
    public void Update(string displayName,                   
                   string codeName,
                   decimal price,
                   string description,
                   IEnumerable<string> tags,
                   int productTypeId,                   
                   DateTimeOffset creationTime)
    {
        SetDetails(displayName, price, codeName, description, tags, productTypeId);
        SetAuditOnUpdate(creationTime);
    }
    // Assigns values to Product fields but runs checks before and regulates string values.
    private void SetDetails(string displayName, decimal price, string codeName, string description, IEnumerable<string> tags, int productTypeId)
    {
        if(string.IsNullOrWhiteSpace(displayName) || displayName.Length > 512)
        {
            throw new DomainException("DisplayName must be between 1 and 512 characters.");
        }
        if(string.IsNullOrWhiteSpace(codeName) || codeName.Length > 512)
        {
            throw new DomainException("CodeName must be between 1 and 512 characters.");
        }
        if(price < 0)
        {
            throw new DomainException("Price must be non-negative.");
        }
        if(description is null || description.Length > 2048)
        {
            throw new DomainException("DescriptionName must be between 1 and 2048 characters.");
        }
        if(tags is null)
        {
            throw new DomainException("Tags collection is required.");
        }
        var tagList = tags.ToList();
        if(tagList.Any(x => string.IsNullOrWhiteSpace(x)))
        {
            throw new DomainException("Tags cannot contain empty of whitespace strings");
        }
        if(productTypeId <= 0)
        {
            throw new DomainException("A valid ProductTypeId is required.");
        }
        
        // Trim leading/trailing spaces to keep stored values clean and consistent.
        DisplayName = displayName.Trim();
        Price = price;
        CodeName = codeName.Trim();
        Description = description;
        Tags = tagList.Select(t => t.Trim()).ToList();
        ProductTypeId = productTypeId;
    }
    #endregion
}