using System.Text;

namespace Web.Api.Middleware;

public class RequestBodyLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestBodyLoggingMiddleware> _logger;

    public RequestBodyLoggingMiddleware(RequestDelegate next, ILogger<RequestBodyLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log request bodies for all POST, PUT, PATCH requests to API endpoints
        if ((context.Request.Method == "POST" || context.Request.Method == "PUT" || context.Request.Method == "PATCH") && 
            context.Request.Path.StartsWithSegments("/api"))
        {
            context.Request.EnableBuffering();

            // Read the request body
            string bodyAsText = await ReadRequestBodyAsync(context.Request);
            
            _logger.LogInformation("Raw Request Body for {Method} {Path}: {RequestBody}", 
                context.Request.Method, context.Request.Path, bodyAsText);

            // Reset the request body stream position so the next middleware can read it
            context.Request.Body.Position = 0;
        }

        await _next(context);
    }

    private async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        using var reader = new StreamReader(
            request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            leaveOpen: true);

        string body = await reader.ReadToEndAsync();
        return body;
    }
}