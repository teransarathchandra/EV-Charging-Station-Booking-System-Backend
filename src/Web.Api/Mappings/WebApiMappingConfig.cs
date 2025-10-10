/*
 * -----------------------------------------------------------
 * File:     WebApiMappingConfig.cs
 * Purpose:  Configures object mapping settings for the Web API layer.
 * Author:   Dulanga Wimalagunasekara
 * Date:     27-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Users.Register;
using Mapster;
using RegisterUserEndpoint = Web.Api.Endpoints.Users.Register;

namespace Web.Api.Mappings;

// Configures the Web API mappings and routes.

public static class WebApiMappingConfig
{
    public static void Configure()
    {
        ConfigureUserMappings();
    // Configures user-specific object-to-object mappings in the application
    }

    private static void ConfigureUserMappings()
    {
        // Configures a type adapter to map RegisterUserEndpoint.Request to RegisterUserCommand instances
        TypeAdapterConfig<RegisterUserEndpoint.Request, RegisterUserCommand>
            .NewConfig()
            .Map(dest => dest.Email, src => src.Email)
            // Maps the FirstName property from source to destination object.
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName, src => src.LastName)
            .Map(dest => dest.Password, src => src.Password);
    }
}
