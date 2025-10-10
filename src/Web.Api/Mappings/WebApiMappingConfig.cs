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

public static class WebApiMappingConfig
{
    public static void Configure()
    {
        ConfigureUserMappings();
    }

    private static void ConfigureUserMappings()
    {
        TypeAdapterConfig<RegisterUserEndpoint.Request, RegisterUserCommand>
            .NewConfig()
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.FirstName, src => src.FirstName)
            .Map(dest => dest.LastName, src => src.LastName)
            .Map(dest => dest.Password, src => src.Password);
    }
}
