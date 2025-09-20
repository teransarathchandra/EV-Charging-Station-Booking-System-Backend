using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Todos;

public sealed class TodoItem : Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }
    
    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId UserId { get; set; }
    
    [BsonElement("description")]
    [Required]
    public string Description { get; set; } = string.Empty;
    
    [BsonElement("dueDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? DueDate { get; set; }
    
    [BsonElement("labels")]
    public List<string> Labels { get; set; } = [];
    
    [BsonElement("isCompleted")]
    public bool IsCompleted { get; set; }
    
    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; }
    
    [BsonElement("completedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? CompletedAt { get; set; }
    
    [BsonElement("priority")]
    [BsonRepresentation(BsonType.String)]
    public Priority Priority { get; set; }

    public TodoItem()
    {
        Id = ObjectId.GenerateNewId();
    }
}
