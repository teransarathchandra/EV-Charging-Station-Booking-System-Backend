/*
 * -----------------------------------------------------------
 * File:     ApplicationBuilderExtensions.cs
 * Purpose:  Provides extension methods for IApplicationBuilder configuration.
 * Author:   Dulanga Wimalagunasekara
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Asp.Versioning.ApiExplorer;

namespace Web.Api.Extensions;

// Configures Swagger middleware and UI for the web application.

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSwaggerWithUi(this WebApplication app)
    {
        IApiVersionDescriptionProvider apiVersionDescriptionProvider = 
            app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UseSwagger();
        // Configures Swagger UI to include documentation for each API version.
        app.UseSwaggerUI(options =>
        {
            foreach (ApiVersionDescription description in apiVersionDescriptionProvider.ApiVersionDescriptions)
            {
                string url = $"/swagger/{description.GroupName}/swagger.json";
                string name = $"EV Booking API {description.GroupName.ToUpperInvariant()}";
                
                // Checks if the description indicates a deprecated item
                
                if (description.IsDeprecated)
                {
                    name += " (Deprecated)";
                }
                
                options.SwaggerEndpoint(url, name);
            }
            
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
            options.DefaultModelsExpandDepth(-1);
            options.DisplayRequestDuration();
        });

        return app;
    }
}
