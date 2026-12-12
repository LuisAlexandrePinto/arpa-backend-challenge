namespace ArpaBackendChallenge.Api.Contracts.Products;

public record CreateProductRequest(
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId);