using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.EVOwners;

public sealed class EVOwner : Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    [BsonElement("nic")]
    [Required]
    [StringLength(20)]
    public string NIC { get; set; } = string.Empty;

    [BsonElement("firstName")]
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [BsonElement("lastName")]
    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [BsonElement("email")]
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [BsonElement("phoneNumber")]
    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [BsonElement("passwordHash")]
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonElement("deactivatedDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? DeactivatedDate { get; set; }

    [BsonElement("deactivatedBy")]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId? DeactivatedBy { get; set; }

    public EVOwner()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
    }

    public EVOwner(string nic, string firstName, string lastName, string email, string phoneNumber, string passwordHash) : this()
    {
        NIC = nic;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
    }

    public string FullName => $"{FirstName} {LastName}";

    public void Deactivate(ObjectId deactivatedByUserId)
    {
        IsActive = false;
        DeactivatedDate = DateTime.UtcNow;
        DeactivatedBy = deactivatedByUserId;
    }
}
