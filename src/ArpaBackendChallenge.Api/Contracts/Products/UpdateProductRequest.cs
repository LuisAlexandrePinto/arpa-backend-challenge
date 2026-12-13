namespace ArpaBackendChallenge.Api.Contracts.Products;

// Input contract for updating an existing product.
public record UpdateProductRequest(
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId);