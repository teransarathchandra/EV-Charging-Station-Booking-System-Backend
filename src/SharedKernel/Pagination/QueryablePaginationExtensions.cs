using System.Globalization;
using System.Linq.Expressions;

namespace SharedKernel.Pagination;

// Applies search filtering to an IQueryable based on specified search properties and term

/// <summary>
/// Base extension methods for IQueryable to support pagination
/// </summary>
public static class QueryablePaginationExtensions
{
    /// <summary>
    /// Applies search filtering to an IQueryable
    /// </summary>
    /// <typeparam name="T">The type of the queryable</typeparam>
    /// <param name="queryable">The queryable to filter</param>
    /// <param name="searchTerm">The search term</param>
    /// <param name="searchProperties">The properties to search in</param>
    /// <returns>Filtered queryable</returns>
    public static IQueryable<T> ApplySearch<T>(
        this IQueryable<T> queryable,
        string? searchTerm,
        params Expression<Func<T, string>>[] searchProperties)
    {
        if (string.IsNullOrWhiteSpace(searchTerm) || searchProperties.Length == 0)
        {
            return queryable;
        }
        
        string searchTermUpper = searchTerm.ToUpperInvariant();
        ParameterExpression parameter = Expression.Parameter(typeof(T), "x");
        
        Expression? combinedExpression = null;
        
        // Iterates over each search property expression to process or evaluate them.
        
        foreach (Expression<Func<T, string>> property in searchProperties)
        {
            InvocationExpression propertyBody = Expression.Invoke(property, parameter);
            
            // MongoDB doesn't support StringComparison.OrdinalIgnoreCase
            // Use ToUpper() comparison instead for case-insensitive search
            System.Reflection.MethodInfo toUpperMethod = typeof(string).GetMethod("ToUpper", Type.EmptyTypes)!;
            MethodCallExpression propertyToUpper = Expression.Call(propertyBody, toUpperMethod);
            
            // Retrieves the MethodInfo for the String.Contains method with a specific parameter type.
            
            System.Reflection.MethodInfo containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
            MethodCallExpression containsCall = Expression.Call(
                propertyToUpper,
                containsMethod,
                Expression.Constant(searchTermUpper));
            
            combinedExpression = combinedExpression == null 
                ? containsCall 
                : Expression.OrElse(combinedExpression, containsCall);
        // Checks if the combined expression is not null before proceeding
        }
        
        if (combinedExpression != null)
        {
            var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
            queryable = queryable.Where(lambda);
        }
        
        return queryable;
    // Applies dynamic sorting to an IQueryable based on specified sort parameters and mappings
    }
    
    /// <summary>
    /// Applies sorting to an IQueryable
    /// </summary>
    /// <typeparam name="T">The type of the queryable</typeparam>
    /// <param name="queryable">The queryable to sort</param>
    /// <param name="sortBy">The property to sort by</param>
    /// <param name="sortOrder">The sort order (asc/desc)</param>
    /// <param name="sortMappings">Dictionary mapping sort field names to expressions</param>
    /// <returns>Sorted queryable</returns>
    public static IQueryable<T> ApplySorting<T>(
        this IQueryable<T> queryable,
        string? sortBy,
        string? sortOrder,
        Dictionary<string, Expression<Func<T, object>>>? sortMappings = null)
    {
        if (string.IsNullOrWhiteSpace(sortBy) || sortMappings == null)
        {
            return queryable;
        }
        
        string sortKey = sortBy.ToUpperInvariant();
        // Attempts to retrieve the sort expression associated with the specified sort key from the sortMappings dictionary.
        if (!sortMappings.TryGetValue(sortKey, out Expression<Func<T, object>>? sortExpression))
        {
            return queryable;
        }
        
        bool ascending = string.IsNullOrWhiteSpace(sortOrder) || 
                        sortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase);
        
        return ascending 
            ? queryable.OrderBy(sortExpression)
            : queryable.OrderByDescending(sortExpression);
    }
}