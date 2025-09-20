using MongoDB.Bson;

namespace Application.Todos.GetById;

public sealed class TodoResponse
{
    public ObjectId Id { get; set; }
    public ObjectId UserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public List<string> Labels { get; set; } = [];
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
