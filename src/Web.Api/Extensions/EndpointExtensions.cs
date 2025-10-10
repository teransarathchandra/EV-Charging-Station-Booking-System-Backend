/*
 * -----------------------------------------------------------
 * File:     EndpointExtensions.cs
 * Purpose:  Provides extension methods for endpoint registration and mapping.
 * Author:   Dulanga Wimalagunasekara
 * Date:     04-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using System.Reflection;
using Asp.Versioning;
using Asp.Versioning.Builder;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Web.Api.Endpoints;

namespace Web.Api.Extensions;

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        ServiceDescriptor[] serviceDescriptors = assembly
            .DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false } &&
                           type.IsAssignableTo(typeof(IEndpoint)))
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))
            .ToArray();

        services.TryAddEnumerable(serviceDescriptors);

        return services;
    }

    public static IApplicationBuilder MapEndpoints(
        this WebApplication app,
        RouteGroupBuilder? routeGroupBuilder = null)
    {
        IEnumerable<IEndpoint> endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();

        var endpointsByVersion = endpoints
            .SelectMany(endpoint => endpoint.GetApiVersions()
                .Select(version => new { Version = version, Endpoint = endpoint, Tag = endpoint.GetTag() }))
            .GroupBy(x => x.Version)
            .ToList();

        foreach (var versionGroup in endpointsByVersion)
        {
            ApiVersion version = versionGroup.Key;
            
            ApiVersionSet apiVersionSet = app.NewApiVersionSet()
                .HasApiVersion(version)
                .ReportApiVersions()
                .Build();

            RouteGroupBuilder versionedGroup = app
                .MapGroup($"api/v{{version:apiVersion}}")
                .WithApiVersionSet(apiVersionSet)
                .MapToApiVersion(version);

            foreach (var item in versionGroup)
            {
                item.Endpoint.MapEndpoint(versionedGroup);
            }
        }

        return app;
    }

    public static RouteHandlerBuilder HasPermission(this RouteHandlerBuilder app, string permission)
    {
        return app.RequireAuthorization(permission);
    }
}
