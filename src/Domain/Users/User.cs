using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Users;

/// <summary>
/// Represents a system user with administrative or operational access
/// Users can be either Backoffice staff or Station Operators
/// </summary>
public sealed class User : Entity
{
    /// <summary>
    /// Unique identifier for the user document in MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    /// <summary>
    /// User's first name
    /// </summary>
    [BsonElement("firstName")]
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User's last name
    /// </summary>
    [BsonElement("lastName")]
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Hashed password for authentication
    /// </summary>
    [BsonElement("passwordHash")]
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// User's role ID in the system (references UserRole entity)
    /// </summary>
    [BsonElement("userRoleId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId UserRoleId { get; set; }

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
    public DateTime? LastLoginDate { get; set; }

    public User()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
    }

    public User(string firstName, string lastName, string email, ObjectId userRoleId, string passwordHash) : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UserRoleId = userRoleId;
        PasswordHash = passwordHash;
    }
}
