using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.UserRoles;

/// <summary>
/// Represents a user role in the system that can be assigned to Users or EVOwners
/// Provides a unified role system across different user types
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
    /// Name of the role (Admin, BackofficeOperator, EVUser)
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
        public const string Admin = "Admin";
        public const string BackofficeOperator = "BackofficeOperator";
        public const string EVUser = "EVUser";
    }

    /// <summary>
    /// Creates the default Admin role
    /// </summary>
    public static UserRole CreateAdminRole() => new(RoleNames.Admin, "System administrator with full access to all features and user management");

    /// <summary>
    /// Creates the default BackofficeOperator role
    /// </summary>
    public static UserRole CreateBackofficeOperatorRole() => new(RoleNames.BackofficeOperator, "Back office operator with access to manage charging stations and bookings");

    /// <summary>
    /// Creates the default EVUser role
    /// </summary>
    public static UserRole CreateEVUserRole() => new(RoleNames.EVUser, "Electric vehicle owner with access to make bookings and manage their account");
}