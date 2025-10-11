using Microsoft.Extensions.Primitives;
using Serilog.Context;

namespace Web.Api.Middleware;

// Middleware class for logging request context, initialized with the next request delegate in the pipeline

public class RequestContextLoggingMiddleware(RequestDelegate next)
{
    private const string CorrelationIdHeaderName = "Correlation-Id";

    // Handles an HTTP request asynchronously within the middleware pipeline

    public Task Invoke(HttpContext context)
    {
        // Pushes a correlation ID property into the logging context for the duration of the using block
        using (LogContext.PushProperty("CorrelationId", GetCorrelationId(context)))
        {
            return next.Invoke(context);
        // Retrieves the correlation ID from the provided HTTP context.
        }
    }

    private static string GetCorrelationId(HttpContext context)
    {
        context.Request.Headers.TryGetValue(
            CorrelationIdHeaderName,
            out StringValues correlationId);

        return correlationId.FirstOrDefault() ?? context.TraceIdentifier;
    }
}
