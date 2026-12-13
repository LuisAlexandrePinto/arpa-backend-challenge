namespace ArpaBackendChallenge.Api.Contracts.ProductTypes;

// Input contract for creating a product type (excludes server-generated fields like Id and audit timestamps).
public record CreateProductTypeRequest(string DisplayName, string CodeName);