using ArpaBackendChallenge.Domain.Entities;

namespace ArpaBackendChallenge.Application.ProductTypes.DTOs;

public record ProductTypeResponse(
    int Id,
    string DisplayName,
    string CodeName,
    DateTimeOffset CreationDatetime,
    DateTimeOffset LastUpdateDatetime)
{
    public static ProductTypeResponse FromEntity(ProductType entity) => new (
        entity.Id,
        entity.DisplayName,
        entity.CodeName,
        entity.CreationDateTime,
        entity.LastUpdateDateTime);
}
