using Application.Abstractions.Messaging;
using Application.Todos.Delete;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Todos;

internal sealed class Delete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("todos/{id}", async (
            string id,
            ICommandHandler<DeleteTodoCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }
            
            var command = new DeleteTodoCommand(objectId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Todos)
        .WithName("DeleteTodo")
        .WithSummary("Delete todo item")
        .WithDescription("Permanently deletes a todo item from the user's list")
        .Produces(204)
        .Produces<Error>(400)
        .Produces(401)
        .Produces(404)
        .RequireAuthorization();
    }
}
