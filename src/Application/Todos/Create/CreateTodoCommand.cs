using Application.Abstractions.Messaging;
using Domain.Todos;
using MongoDB.Bson;

namespace Application.Todos.Create;

public sealed class CreateTodoCommand : ICommand<ObjectId>
{
    public ObjectId UserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public List<string> Labels { get; set; } = [];
    public Priority Priority { get; set; }
}
