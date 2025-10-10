/*
 * -----------------------------------------------------------
 * File:     IEndpoint.cs
 * Purpose:  Defines the interface contract for API endpoints.
 * Author:   Dulanga Wimalagunasekara
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Asp.Versioning;

namespace Web.Api.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
    
    // Retrieves an array of available API versions.
    
    ApiVersion[] GetApiVersions() => [new ApiVersion(1)];
    
    // Returns a string representing a tag based on specific logic or input.
    
    string GetTag() => "Default";
}
