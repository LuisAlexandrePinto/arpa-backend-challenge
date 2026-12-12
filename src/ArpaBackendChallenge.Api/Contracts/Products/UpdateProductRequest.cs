namespace ArpaBackendChallenge.Api.Contracts.Products;

public record UpdateProductRequest(
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId);