/*
 * -----------------------------------------------------------
 * File:     ServiceCollectionExtensions.cs
 * Purpose:  Provides extension methods for IServiceCollection configuration.
 * Author:   Prashan Samarathunge
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

namespace Web.Api.Extensions;

// Adds Swagger generation with authentication support to the service collection

internal static class ServiceCollectionExtensions
{
    internal static IServiceCollection AddSwaggerGenWithAuth(this IServiceCollection services)
    {
        services.AddSwaggerGen(o =>
        {
            o.CustomSchemaIds(id => id.FullName!.Replace('+', '-'));

            IApiVersionDescriptionProvider provider = services.BuildServiceProvider().GetRequiredService<IApiVersionDescriptionProvider>();
            
            // Iterates through each API version description provided by the API version provider
            
            foreach (ApiVersionDescription description in provider.ApiVersionDescriptions)
            {
                o.SwaggerDoc(description.GroupName, new OpenApiInfo
                {
                    Title = "EV Charging Station Booking API",
                    Version = description.ApiVersion.ToString(),
                    Description = description.IsDeprecated 
                        ? "⚠️ This API version is deprecated and will be removed in future releases."
                        : "API for managing EV charging station bookings and user operations.",
                    Contact = new OpenApiContact
                    {
                        Name = "EV Booking Support",
                        Email = "support@evbooking.com"
                    }
                });
            }

            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "JWT Authentication",
                Description = "Enter your JWT token in this field",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                BearerFormat = "JWT"
            };

            o.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);

            var securityRequirement = new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = JwtBearerDefaults.AuthenticationScheme
                        }
                    },
                    []
                }
            };

            o.AddSecurityRequirement(securityRequirement);
        });

        return services;
    }
}
