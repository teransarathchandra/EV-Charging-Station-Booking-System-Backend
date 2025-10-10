namespace SharedKernel.Pagination;

/// <summary>
/// Represents pagination parameters for offset-based pagination
/// </summary>
public sealed record PaginationRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public string? SortOrder { get; init; } = "asc";
    
    /// <summary>
    /// Maximum allowed page size to prevent performance issues
    /// </summary>
    public const int MaxPageSize = 100;
    
    // Retrieves pagination parameters after validating and applying size limits
    
    /// <summary>
    /// Gets validated pagination parameters with size limits
    /// </summary>
    public PaginationRequest GetValidated()
    {
        return this with 
        { 
            Page = Math.Max(1, Page),
            PageSize = Math.Min(Math.Max(1, PageSize), MaxPageSize)
        };
    }
}

/// <summary>
/// Represents pagination parameters for cursor-based pagination
/// </summary>
public sealed record CursorPaginationRequest
{
    public string? Cursor { get; init; }
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public string? SortOrder { get; init; } = "asc";
    
    /// <summary>
    /// Maximum allowed page size to prevent performance issues
    /// </summary>
    public const int MaxPageSize = 100;
    
    // Retrieves validated pagination parameters within size limits
    
    /// <summary>
    /// Gets validated pagination parameters with size limits
    /// </summary>
    public CursorPaginationRequest GetValidated()
    {
        return this with 
        { 
            PageSize = Math.Min(Math.Max(1, PageSize), MaxPageSize)
        };
    }
}