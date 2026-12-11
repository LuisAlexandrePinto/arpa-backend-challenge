using ArpaBackendChallenge.Domain.Entities;

namespace ArpaBackendChallenge.Application.Products.DTOs;

public record ProductResponse(
    int Id,
    string DisplayName,
    string CodeName,
    decimal Price,
    string Description,
    IReadOnlyList<string> Tags,
    int ProductTypeId,
    string ProductTypeName,
    DateTimeOffset CreationDatetime,
    DateTimeOffset LastUpdateDatetime)
{
    public static ProductResponse FromEntity(Product entity, string productTypeName) => new (
        entity.Id,
        entity.DisplayName,
        entity.CodeName,
        entity.Price,
        entity.Description,
        entity.Tags,
        entity.ProductTypeId,
        productTypeName,
        entity.CreationDateTime,
        entity.LastUpdateDateTime);
}
