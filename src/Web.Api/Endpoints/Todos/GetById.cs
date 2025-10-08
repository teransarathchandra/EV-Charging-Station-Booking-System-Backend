using Application.Abstractions.Messaging;
using Application.Todos.Get;
using Application.Todos.GetById;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Todos;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("todos/{id}", async (
            string id,
            IQueryHandler<GetTodoByIdQuery, TodoResponse> handler,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return Results.BadRequest("Invalid ID format");
            }

            var query = new GetTodoByIdQuery(objectId);

            Result<TodoResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Todos)
        .WithName("GetTodoById")
        .WithSummary("Get todo item by ID")
        .WithDescription("Retrieves a specific todo item by its unique identifier")
        .Produces<TodoResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(404)
        .RequireAuthorization();
    }
}
