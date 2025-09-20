using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.EVOwners;

/// <summary>
/// Represents an Electric Vehicle owner who can make charging station bookings
/// NIC serves as the primary business identifier for EV owners
/// </summary>
public sealed class EVOwner : Entity
{
    /// <summary>
    /// Unique identifier for the EV owner document in MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    /// <summary>
    /// National Identity Card number - primary business key (unique)
    /// </summary>
    [BsonElement("nic")]
    [Required]
    [StringLength(20)]
    public string NIC { get; set; } = string.Empty;

    /// <summary>
    /// EV owner's first name
    /// </summary>
    [BsonElement("firstName")]
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// EV owner's last name
    /// </summary>
    [BsonElement("lastName")]
    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// EV owner's email address for communication and login
    /// </summary>
    [BsonElement("email")]
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// EV owner's phone number for contact
    /// </summary>
    [BsonElement("phoneNumber")]
    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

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
    /// Indicates whether the EV owner account is active
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date and time when the EV owner account was created
    /// </summary>
    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Date and time when the account was deactivated (if applicable)
    /// </summary>
    [BsonElement("deactivatedDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? DeactivatedDate { get; set; }

    /// <summary>
    /// Reference to the User who deactivated this account
    /// </summary>
    [BsonElement("deactivatedBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId? DeactivatedBy { get; set; }

    public EVOwner()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
    }

    public EVOwner(string nic, string firstName, string lastName, string email, string phoneNumber, string passwordHash, ObjectId userRoleId) : this()
    {
        NIC = nic;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
        UserRoleId = userRoleId;
    }

    /// <summary>
    /// Gets the full name of the EV owner
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Deactivates the EV owner account
    /// </summary>
    /// <param name="deactivatedByUserId">ID of the user performing the deactivation</param>
    public void Deactivate(ObjectId deactivatedByUserId)
    {
        IsActive = false;
        DeactivatedDate = DateTime.UtcNow;
        DeactivatedBy = deactivatedByUserId;
    }
}
