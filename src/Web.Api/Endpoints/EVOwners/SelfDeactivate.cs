using System.Security.Claims;
using Application.Abstractions.Messaging;
using Application.EVOwners.SelfDeactivate;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class SelfDeactivate : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("evowners/deactivate", async (
                ClaimsPrincipal user,
                ICommandHandler<SelfDeactivateEVOwnerCommand> handler,
                CancellationToken cancellationToken) =>
            {
                string? nic = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(nic))
                {
                    return Results.Unauthorized();
                }

                SelfDeactivateEVOwnerCommand command = new(nic);

                Result result = await handler.Handle(command, cancellationToken);

                return result.Match(
                    () => Results.Ok(new { message = "Account deactivated successfully" }),
                    CustomResults.Problem);
            })
            .WithTags(Tags.CurrentEVOwner)
            .WithName("SelfDeactivateAccount")
            .WithSummary("Deactivate current ev owner account")
            .WithDescription("Deactivates the authenticated EV owner's account")
            .Produces<object>()
            .Produces(401)
            .Produces<Error>(400)
            .Produces<Error>(404)
            .RequireAuthorization();
    }
}
