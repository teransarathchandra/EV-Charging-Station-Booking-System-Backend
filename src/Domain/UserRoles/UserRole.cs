using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.UserRoles;

public sealed class UserRole : Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    [BsonElement("name")]
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [BsonElement("description")]
    [StringLength(255)]
    public string Description { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    public UserRole()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
    }

    public UserRole(string name, string description) : this()
    {
        Name = name;
        Description = description;
    }

    public static class RoleNames
    {
        public const string Backoffice = "Backoffice";
        public const string StationOperator = "StationOperator";
    }

    public static UserRole CreateBackofficeRole() => new(RoleNames.Backoffice, "Back office user with access to system administration functions");

    public static UserRole CreateStationOperatorRole() => new(RoleNames.StationOperator, "Station operator with limited access for managing charging station operations");

    public void Deactivate()
    {
        IsActive = false;
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(Error.Conflict("UserRole.AlreadyActive", "This role is already active"));
        }

        IsActive = true;
        return Result.Success();
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }

    public bool IsBackoffice() => Name == RoleNames.Backoffice;
    
    public bool IsStationOperator() => Name == RoleNames.StationOperator;
}