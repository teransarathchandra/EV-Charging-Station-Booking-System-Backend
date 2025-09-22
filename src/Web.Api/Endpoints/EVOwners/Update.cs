using Application.Abstractions.Messaging;
using Application.EVOwners.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.EVOwners;

internal sealed class Update : IEndpoint
{
    public sealed record Request(
        string NIC,
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("evowners/{nic}", async (
            string nic,
            Request request,
            ICommandHandler<UpdateEVOwnerCommand> handler) =>
        {
            var command = new UpdateEVOwnerCommand(
                nic, // Current NIC from route
                request.NIC, // New NIC from request body
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber);

            Result result = await handler.Handle(command, CancellationToken.None);

            return result.Match(() => Results.NoContent(), CustomResults.Problem);
        })
        .WithTags(Tags.EVOwners)
        .RequireAuthorization(Permissions.EVOwnersManage);
    }
}