namespace SharedKernel.Pagination;

/// <summary>
/// Represents pagination metadata for offset-based pagination
/// </summary>
public sealed record PaginationMetadata
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public bool HasPrevious { get; init; }
    public bool HasNext { get; init; }
    
    public PaginationMetadata(int page, int pageSize, int totalCount)
    {
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        HasPrevious = page > 1;
        HasNext = page < TotalPages;
    }
}

/// <summary>
/// Represents pagination metadata for cursor-based pagination
/// </summary>
public sealed record CursorPaginationMetadata
{
    public int PageSize { get; init; }
    public bool HasNext { get; init; }
    public bool HasPrevious { get; init; }
    public string? NextCursor { get; init; }
    public string? PreviousCursor { get; init; }
    public int? TotalCount { get; init; } // Optional for performance reasons
    
    public CursorPaginationMetadata(int pageSize, bool hasNext, bool hasPrevious, 
        string? nextCursor = null, string? previousCursor = null, int? totalCount = null)
    {
        PageSize = pageSize;
        HasNext = hasNext;
        HasPrevious = hasPrevious;
        NextCursor = nextCursor;
        PreviousCursor = previousCursor;
        TotalCount = totalCount;
    }
}