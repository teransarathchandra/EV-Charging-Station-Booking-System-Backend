using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Pagination;

namespace Infrastructure.Pagination;

/// <summary>
/// Entity Framework Core-specific pagination extension methods
/// </summary>
public static class EFPaginationExtensions
{
    /// <summary>
    /// Applies offset-based pagination to an IQueryable using Entity Framework Core
    /// </summary>
    /// <typeparam name="T">The type of the queryable</typeparam>
    /// <param name="queryable">The queryable to paginate</param>
    /// <param name="request">The pagination request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged response</returns>
    public static async Task<PagedResponse<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> queryable,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        PaginationRequest validatedRequest = request.GetValidated();
        
        // Get total count before applying pagination
        int totalCount = await queryable.CountAsync(cancellationToken);
        
        // Apply pagination
        List<T> items = await queryable
            .Skip((validatedRequest.Page - 1) * validatedRequest.PageSize)
            .Take(validatedRequest.PageSize)
            .ToListAsync(cancellationToken);
        
        return PagedResponse<T>.Create(items, validatedRequest.Page, validatedRequest.PageSize, totalCount);
    }
    
    /// <summary>
    /// Applies offset-based pagination to an IQueryable with custom mapping using Entity Framework Core
    /// </summary>
    /// <typeparam name="TSource">The source type</typeparam>
    /// <typeparam name="TResult">The result type</typeparam>
    /// <param name="queryable">The queryable to paginate</param>
    /// <param name="request">The pagination request</param>
    /// <param name="selector">The mapping selector</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged response with mapped items</returns>
    public static async Task<PagedResponse<TResult>> ToPaginatedListAsync<TSource, TResult>(
        this IQueryable<TSource> queryable,
        PaginationRequest request,
        Expression<Func<TSource, TResult>> selector,
        CancellationToken cancellationToken = default)
    {
        PaginationRequest validatedRequest = request.GetValidated();
        
        // Get total count before applying pagination
        int totalCount = await queryable.CountAsync(cancellationToken);
        
        // Apply pagination and mapping
        List<TResult> items = await queryable
            .Skip((validatedRequest.Page - 1) * validatedRequest.PageSize)
            .Take(validatedRequest.PageSize)
            .Select(selector)
            .ToListAsync(cancellationToken);
        
        return PagedResponse<TResult>.Create(items, validatedRequest.Page, validatedRequest.PageSize, totalCount);
    }
    
    /// <summary>
    /// Applies cursor-based pagination to an IQueryable using Entity Framework Core
    /// </summary>
    /// <typeparam name="T">The type of the queryable</typeparam>
    /// <param name="queryable">The queryable to paginate</param>
    /// <param name="request">The cursor pagination request</param>
    /// <param name="cursorSelector">The cursor selector expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A cursor paged response</returns>
    public static async Task<CursorPagedResponse<T>> ToCursorPaginatedListAsync<T>(
        this IQueryable<T> queryable,
        CursorPaginationRequest request,
        Expression<Func<T, string>> cursorSelector,
        CancellationToken cancellationToken = default)
    {
        CursorPaginationRequest validatedRequest = request.GetValidated();
        Func<T, string> compiledCursorSelector = cursorSelector.Compile();
        
        // Applies cursor filtering if a valid cursor is provided
        
        // Apply cursor filter if provided
        if (!string.IsNullOrWhiteSpace(validatedRequest.Cursor))
        {
            // Note: This is a simplified implementation. In practice, you might want to use
            // a more sophisticated cursor encoding/decoding mechanism
            queryable = queryable.Where(CreateCursorFilter<T>(validatedRequest.Cursor));
        }
        
        // Take one extra to determine if there's a next page
        List<T> items = await queryable
            .Take(validatedRequest.PageSize + 1)
            .ToListAsync(cancellationToken);
        
        bool hasNext = items.Count > validatedRequest.PageSize;
        // Checks if there are more elements to process in the collection
        if (hasNext)
        {
            items.RemoveAt(items.Count - 1);
        }
        
        string? nextCursor = hasNext && items.Count > 0 
            ? compiledCursorSelector(items[items.Count - 1]) 
            : null;
            
        string? previousCursor = items.Count > 0 && !string.IsNullOrWhiteSpace(validatedRequest.Cursor)
            ? compiledCursorSelector(items[0])
            : null;
        
        return CursorPagedResponse<T>.Create(
            items, 
            validatedRequest.PageSize, 
            hasNext, 
            !string.IsNullOrWhiteSpace(validatedRequest.Cursor),
            nextCursor,
            previousCursor);
    }
    
    /// <summary>
    /// Combines search, sorting, and pagination into a single fluent operation
    /// </summary>
    /// <typeparam name="T">The type of the queryable</typeparam>
    /// <param name="queryable">The queryable to process</param>
    /// <param name="searchTerm">Optional search term</param>
    /// <param name="searchProperties">Properties to search in</param>
    /// <param name="sortBy">Property to sort by</param>
    /// <param name="sortOrder">Sort order (asc/desc)</param>
    /// <param name="sortMappings">Dictionary mapping sort field names to expressions</param>
    /// <param name="paginationRequest">Pagination request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paged response with search and sorting applied</returns>
    public static async Task<PagedResponse<T>> ApplySearchSortAndPaginateAsync<T>(
        this IQueryable<T> queryable,
        string? searchTerm,
        Expression<Func<T, string>>[] searchProperties,
        string? sortBy,
        string? sortOrder,
        Dictionary<string, Expression<Func<T, object>>>? sortMappings,
        PaginationRequest paginationRequest,
        CancellationToken cancellationToken = default)
    {
        // Apply search
        queryable = queryable.ApplySearch(searchTerm, searchProperties);
        
        // Apply sorting
        queryable = queryable.ApplySorting(sortBy, sortOrder, sortMappings);
        
        // Apply pagination
        return await queryable.ToPaginatedListAsync(paginationRequest, cancellationToken);
    // Creates a simplified cursor-based filter expression for querying entities of type T based on a string cursor value
    }
    
    /// <summary>
    /// Creates a cursor filter expression (simplified implementation)
    /// This is a basic implementation that assumes string-based cursors
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    /// <param name="cursor">The cursor value</param>
    /// <returns>Filter expression</returns>
    private static Expression<Func<T, bool>> CreateCursorFilter<T>(string cursor)
    {
        // This is a simplified implementation for demonstration
        // In a real-world scenario, you would:
        // 1. Decode the cursor to extract the actual values
        // 2. Create appropriate comparisons based on the cursor strategy
        // 3. Handle different data types appropriately
        
        ParameterExpression parameter = Expression.Parameter(typeof(T), "x");
        
        // Example: Assuming we're using Id property as cursor
        // You would replace this with your actual cursor logic
        try
        {
            System.Reflection.PropertyInfo? property = typeof(T).GetProperty("Id");
            // Checks if the property is not null before proceeding
            if (property != null)
            {
                MemberExpression propertyAccess = Expression.Property(parameter, property);
                ConstantExpression cursorValue = Expression.Constant(cursor);
                
                // Checks if the property type is a string to handle string-specific logic
                
                // If Id is string type
                if (property.PropertyType == typeof(string))
                {
                    BinaryExpression comparison = Expression.GreaterThan(
                        propertyAccess,
                        cursorValue);
                    return Expression.Lambda<Func<T, bool>>(comparison, parameter);
                // Converts cursor to Guid if the property type is Guid and parsing succeeds
                }
                
                // If Id is Guid type, convert cursor to Guid
                if (property.PropertyType == typeof(Guid) && Guid.TryParse(cursor, out Guid guidValue))
                {
                    ConstantExpression guidConstant = Expression.Constant(guidValue);
                    MethodCallExpression propertyToString = Expression.Call(propertyAccess, "ToString", null);
                    MethodCallExpression guidToString = Expression.Call(guidConstant, "ToString", null);
                    BinaryExpression comparison = Expression.GreaterThan(propertyToString, guidToString);
                    return Expression.Lambda<Func<T, bool>>(comparison, parameter);
                }
            }
        }
        catch
        {
            // Fall back to a safe default that returns all items
        }
        
        // Default: return expression that includes all items
        return Expression.Lambda<Func<T, bool>>(Expression.Constant(true), parameter);
    }
}