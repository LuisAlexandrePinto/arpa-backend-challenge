namespace ArpaBackendChallenge.Api.Contracts.ProductTypes;

// Input contract for updating an existing product type.
public record UpdateProductTypeRequest(string DisplayName, string CodeName);