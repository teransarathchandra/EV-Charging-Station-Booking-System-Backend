using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Todos.Create;
using Domain.Todos;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Todos;

internal sealed class Create : IEndpoint
{
    public sealed class Request
    {
        public string Description { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public List<string> Labels { get; set; } = [];
        public int Priority { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("todos", async (
            Request request,
            IUserContext userContext,
            ICommandHandler<CreateTodoCommand, ObjectId> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateTodoCommand
            {
                UserId = userContext.UserId,
                Description = request.Description,
                DueDate = request.DueDate,
                Labels = request.Labels,
                Priority = (Priority)request.Priority
            };

            Result<ObjectId> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Todos)
        .WithName("CreateTodo")
        .WithSummary("Create a new todo item")
        .WithDescription("Creates a new todo item with description, due date, labels, and priority level")
        .Produces<ObjectId>()
        .Produces<Error>(400)
        .Produces(401)
        .RequireAuthorization();
    }
}
