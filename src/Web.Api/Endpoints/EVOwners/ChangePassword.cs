/*
 * -----------------------------------------------------------
 * File:     Deactivate.cs
 * Purpose:  Handles HTTP requests for change password of EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.EVOwners.ChangePassword;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class ChangePassword : IEndpoint
{
    public sealed record Request(string CurrentPassword, string NewPassword);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("evowners/changePassword", async (
                Request request,
                IUserContext userContext,
                ICommandHandler<ChangePasswordCommand> handler,
                CancellationToken cancellationToken) =>
            {
                string nic = userContext.UserIdentifier;

                var command = new ChangePasswordCommand(nic, request.CurrentPassword, request.NewPassword);

                Result result = await handler.Handle(command, cancellationToken);

                return result.Match(
                    () => Results.Ok(new { message = "Password changed successfully" }),
                    CustomResults.Problem);
            })
            .WithTags(Tags.CurrentEVOwner)
            .WithName("ChangeEVOwnerPassword")
            .WithSummary("Change current EV owner password")
            .WithDescription("Changes the authenticated EV owner's password after verifying the current password")
            .Produces<object>()
            .Produces<Error>(400)
            .Produces(401)
            .Produces<Error>(404)
            .RequireAuthorization();
    }
}
