namespace SharedKernel.Pagination;

/// <summary>
/// Represents a paginated response for offset-based pagination
/// </summary>
/// <typeparam name="T">The type of items in the collection</typeparam>
public sealed record PagedResponse<T>
{
    public IReadOnlyCollection<T> Data { get; init; }
    public PaginationMetadata Pagination { get; init; }
    public bool Success { get; init; } = true;
    public string? Message { get; init; }
    
    public PagedResponse(IReadOnlyCollection<T> data, PaginationMetadata pagination, 
        bool success = true, string? message = null)
    {
        Data = data;
        Pagination = pagination;
        Success = success;
        Message = message;
    // Creates a paged response with the provided data and pagination details
    }
    
    /// <summary>
    /// Creates a successful paged response
    /// </summary>
    public static PagedResponse<T> Create(IReadOnlyCollection<T> data, int page, int pageSize, int totalCount)
    {
        var pagination = new PaginationMetadata(page, pageSize, totalCount);
        return new PagedResponse<T>(data, pagination);
    // Creates an empty paged response with specified page and page size
    }
    
    /// <summary>
    /// Creates an empty paged response
    /// </summary>
    public static PagedResponse<T> Empty(int page, int pageSize)
    {
        return Create(Array.Empty<T>(), page, pageSize, 0);
    }
}

/// <summary>
/// Represents a paginated response for cursor-based pagination
/// </summary>
/// <typeparam name="T">The type of items in the collection</typeparam>
public sealed record CursorPagedResponse<T>
{
    public IReadOnlyCollection<T> Data { get; init; }
    public CursorPaginationMetadata Pagination { get; init; }
    public bool Success { get; init; } = true;
    public string? Message { get; init; }
    
    public CursorPagedResponse(IReadOnlyCollection<T> data, CursorPaginationMetadata pagination, 
        bool success = true, string? message = null)
    {
        Data = data;
        Pagination = pagination;
        Success = success;
        Message = message;
    }
    
    /// <summary>
    /// Creates a successful cursor paged response
    /// </summary>
    public static CursorPagedResponse<T> Create(IReadOnlyCollection<T> data, int pageSize, 
        bool hasNext, bool hasPrevious, string? nextCursor = null, string? previousCursor = null, int? totalCount = null)
    {
        var pagination = new CursorPaginationMetadata(pageSize, hasNext, hasPrevious, nextCursor, previousCursor, totalCount);
        return new CursorPagedResponse<T>(data, pagination);
    // Creates an empty cursor-paged response with the specified page size
    }
    
    /// <summary>
    /// Creates an empty cursor paged response
    /// </summary>
    public static CursorPagedResponse<T> Empty(int pageSize)
    {
        return Create(Array.Empty<T>(), pageSize, false, false);
    }
}