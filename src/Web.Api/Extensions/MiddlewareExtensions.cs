/*
 * -----------------------------------------------------------
 * File:     MiddlewareExtensions.cs
 * Purpose:  Provides extension methods for middleware configuration and registration.
 * Author:   Prashan Samarathunge
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Web.Api.Middleware;

namespace Web.Api.Extensions;

// Adds middleware to log request context information during the application's request pipeline

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseRequestContextLogging(this IApplicationBuilder app)
    {
        app.UseMiddleware<RequestContextLoggingMiddleware>();

        return app;
    }
}
