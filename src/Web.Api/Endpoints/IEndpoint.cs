using Asp.Versioning;

namespace Web.Api.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
    
    ApiVersion[] GetApiVersions() => [new ApiVersion(1)];
    
    string GetTag() => "Default";
}
