using Application.Abstractions.Messaging;
using Application.Todos.Complete;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Todos;

internal sealed class Complete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("todos/{id}/complete", async (
            string id,
            ICommandHandler<CompleteTodoCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            var command = new CompleteTodoCommand(objectId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Todos)
        .WithName("CompleteTodo")
        .WithSummary("Mark todo as completed")
        .WithDescription("Marks a todo item as completed, updating its status and completion timestamp")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(404)
        .RequireAuthorization();
    }
}
