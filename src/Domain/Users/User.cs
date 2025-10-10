using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Users;

/*
 * -----------------------------------------------------------
 * File:     User.cs
 * Purpose:  Domain entity representing system users.
 * Author:   Prashan Samarathunge
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
public sealed class User : Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    [BsonElement("firstName")]
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [BsonElement("lastName")]
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    [BsonElement("passwordHash")]
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("userRoleId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required]
    public ObjectId UserRoleId { get; set; }

    [BsonElement("email")]
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [BsonElement("createdDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedDate { get; set; }

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("lastLoginDate")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? LastLoginDate { get; set; }

    [BsonElement("assignedStationIds")]
    [BsonRepresentation(BsonType.ObjectId)]
    public List<ObjectId>? AssignedStationIds { get; set; }

    public User()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        AssignedStationIds = [];
    }

    public User(string firstName, string lastName, string email, ObjectId userRoleId, string passwordHash) : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        UserRoleId = userRoleId;
        PasswordHash = passwordHash;
    }

    public string FullName => $"{FirstName} {LastName}";

    public void Deactivate()
    {
        IsActive = false;
    }

    public Result Activate()
    {
        if (IsActive)
        {
            return Result.Failure(UserErrors.Forbidden);
        }

        IsActive = true;
        return Result.Success();
    }

    public void UpdateLastLogin()
    {
        LastLoginDate = DateTime.UtcNow;
    }

    public Result ChangeRole(ObjectId newRoleId)
    {
        if (newRoleId == ObjectId.Empty)
        {
            return Result.Failure(UserErrors.RoleNotFound);
        }

        UserRoleId = newRoleId;
        return Result.Success();
    }

    public void AssignStation(ObjectId stationId)
    {
        AssignedStationIds ??= [];
        if (!AssignedStationIds.Contains(stationId))
        {
            AssignedStationIds.Add(stationId);
        }
    }

    public void UnassignStation(ObjectId stationId)
    {
        AssignedStationIds?.Remove(stationId);
    }

    public void ClearStationAssignments()
    {
        AssignedStationIds?.Clear();
    }

    public bool IsAssignedToStation(ObjectId stationId)
    {
        return AssignedStationIds?.Contains(stationId) ?? false;
    }

    public bool HasStationAssignments()
    {
        return AssignedStationIds?.Count > 0;
    }
}
