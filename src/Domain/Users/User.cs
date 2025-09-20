using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Represents a system user with administrative or operational access
/// Users can be either Backoffice staff or Station Operators
/// </summary>
namespace Domain.Users;

public sealed class User : Entity
{
    /// <summary>
    /// Unique identifier for the user document in MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    /// <summary>
    /// Unique username for system login
    /// </summary>
    [BsonElement("username")]
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Hashed password for authentication
    /// </summary>
    [BsonElement("passwordHash")]
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// User's role in the system (Backoffice or StationOperator)
    /// </summary>
    [BsonElement("role")]
    [BsonRepresentation(BsonType.String)]
    public UserRole Role { get; set; }

    /// <summary>
    /// User's email address for communication
    /// </summary>
    [BsonElement("email")]
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when the user account was created
    /// </summary>
    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Indicates whether the user account is active
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date and time of the user's last login
    /// </summary>
    [BsonElement("lastLoginDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? LastLoginDate { get; set; }

    public User()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
    }

    public User(string username, string email, UserRole role, string passwordHash) : this()
    {
        Username = username;
        Email = email;
        Role = role;
        PasswordHash = passwordHash;
    }
}
