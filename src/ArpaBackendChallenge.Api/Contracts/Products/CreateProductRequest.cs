namespace ArpaBackendChallenge.Api.Contracts.Products;

// Input contract for creating a product (excludes server-generated fields like Id and audit timestamps).
public record CreateProductRequest(
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId);