using System.Security.Claims;
using Application.Abstractions.Messaging;
using Application.EVOwners.UpdateProfile;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class UpdateProfile : IEndpoint
{
    public sealed record Request(string? Email, string? Phone, string? FirstName = null, string? LastName = null);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("evowners/updateProfile", async (
                Request request,
                ClaimsPrincipal user,
                ICommandHandler<UpdateProfileCommand> handler,
                CancellationToken cancellationToken) =>
            {
                string? nic = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(nic))
                {
                    return Results.Unauthorized();
                }

                UpdateProfileCommand command = new(
                    nic,
                    request.Email,
                    request.Phone,
                    request.FirstName,
                    request.LastName);

                Result result = await handler.Handle(command, cancellationToken);

                return result.Match(
                    () => Results.Ok(new { message = "Profile updated successfully" }),
                    CustomResults.Problem);
            })
            .WithTags(Tags.CurrentEVOwner)
            .WithName("UpdateProfile")
            .WithSummary("Update current EV owner profile")
            .WithDescription("Updates the authenticated EV owner's profile (firstName, lastName, email, phone)")
            .Produces<object>()
            .Produces(401)
            .Produces<Error>(400)
            .Produces<Error>(404)
            .RequireAuthorization();
    }
}
