/*
 * -----------------------------------------------------------
 * File:     DependencyInjection.cs
 * Purpose:  Configures dependency injection for Web API layer services.
 * Author:   Dulanga Wimalagunasekara
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using System.Text.Json;
using System.Text.Json.Serialization;
using Web.Api.Infrastructure;
using Web.Api.Mappings;

namespace Web.Api;

// Adds presentation layer services to the dependency injection container

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.SerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            options.SerializerOptions.PropertyNameCaseInsensitive = true;
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        });

        // Configures the services to add controllers with custom JSON serialization options.

        // REMARK: If you want to use Controllers, you'll need this.
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
            });

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        WebApiMappingConfig.Configure();

        return services;
    }
}
