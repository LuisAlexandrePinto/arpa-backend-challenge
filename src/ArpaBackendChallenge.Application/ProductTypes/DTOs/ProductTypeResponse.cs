using ArpaBackendChallenge.Domain.Entities;

namespace ArpaBackendChallenge.Application.ProductTypes.DTOs;

// Read-only DTO returned by product type endpoints.
public record ProductTypeResponse(
    int Id,
    string DisplayName,
    string CodeName,
    DateTimeOffset CreationDatetime,
    DateTimeOffset LastUpdateDatetime)
{
    // Maps a ProductType domain entity to its API response representation.
    public static ProductTypeResponse FromEntity(ProductType entity) => new (
        entity.Id,
        entity.DisplayName,
        entity.CodeName,
        entity.CreationDateTime,
        entity.LastUpdateDateTime);
}
