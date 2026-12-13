using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace ArpaBackendChallenge.Application.Common.Models;

// Generic wrapper for paginated query results with navigation metadata.
[method: JsonConstructor]
public class PaginatedList<T>(IReadOnlyCollection<T> items, int totalCount, int pageNumber, int pageSize)
{
    #region Properties
    public IReadOnlyCollection<T> Items { get; } = items;
    public int PageNumber { get; } = pageNumber;
    public int PageSize { get; } = pageSize;
    public int TotalCount { get; } = totalCount;
    public int TotalPages { get; } = (int) Math.Ceiling(totalCount / (double) pageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
    #endregion
    
    // Executes a total count query followed by a Skip/Take query for the requested page.
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var count = await source.CountAsync(cancellationToken);
        var items = await source.Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .ToListAsync(cancellationToken);
                                
        return new PaginatedList<T>(items, count, pageNumber, pageSize);                                
    }
}
