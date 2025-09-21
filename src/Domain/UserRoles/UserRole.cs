using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.UserRoles;

/// <summary>
/// Represents a user role in the system that can be assigned to Users
/// Supports only Backoffice and StationOperator roles as per system requirements
/// </summary>
public sealed class UserRole : Entity
{
    /// <summary>
    /// Unique identifier for the user role document in MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    /// <summary>
    /// Name of the role (Backoffice, StationOperator)
    /// </summary>
    [BsonElement("name")]
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the role and its permissions
    /// </summary>
    [BsonElement("description")]
    [StringLength(255)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether this role is active and can be assigned
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date and time when the role was created
    /// </summary>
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

    /// <summary>
    /// Standard role names used in the system
    /// </summary>
    public static class RoleNames
    {
        public const string Backoffice = "Backoffice";
        public const string StationOperator = "StationOperator";
    }

    /// <summary>
    /// Creates the default Backoffice role
    /// </summary>
    public static UserRole CreateBackofficeRole() => new(RoleNames.Backoffice, "Back office user with access to system administration functions");

    /// <summary>
    /// Creates the default StationOperator role
    /// </summary>
    public static UserRole CreateStationOperatorRole() => new(RoleNames.StationOperator, "Station operator with limited access for managing charging station operations");
}