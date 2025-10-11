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

    // Initializes a new instance of the User class.

    public User()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
        AssignedStationIds = [];
    // Initializes a User object with specified personal details, role ID, and password hash.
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

    // Deactivates the current object or component.

    public void Deactivate()
    {
        IsActive = false;
    // Activates the current object or process and returns the result of the operation
    }

    public Result Activate()
    {
        // Checks if the current object or process is active before executing subsequent code
        if (IsActive)
        {
            return Result.Failure(UserErrors.Forbidden);
        }

        IsActive = true;
        return Result.Success();
    // Updates the user's last login timestamp to the current date and time.
    }

    public void UpdateLastLogin()
    {
        LastLoginDate = DateTime.UtcNow;
    // Changes the user's role to the specified new role ID
    }

    public Result ChangeRole(ObjectId newRoleId)
    {
        // Checks if the newRoleId is not set or invalid (empty ObjectId)
        if (newRoleId == ObjectId.Empty)
        {
            return Result.Failure(UserErrors.RoleNotFound);
        }

        UserRoleId = newRoleId;
        return Result.Success();
    // Assigns a station to an entity based on the provided station ID
    }

    public void AssignStation(ObjectId stationId)
    {
        AssignedStationIds ??= [];
        // Checks if the stationId is not already in the list of assigned station IDs
        if (!AssignedStationIds.Contains(stationId))
        {
            AssignedStationIds.Add(stationId);
        // Method to unassign a station identified by its ObjectId from the current context
        }
    }

    public void UnassignStation(ObjectId stationId)
    {
        AssignedStationIds?.Remove(stationId);
    // Clears all station assignment data from the current object
    }

    public void ClearStationAssignments()
    {
        AssignedStationIds?.Clear();
    // Checks if the object is assigned to the specified station ID
    }

    public bool IsAssignedToStation(ObjectId stationId)
    {
        return AssignedStationIds?.Contains(stationId) ?? false;
    // Checks if there are any station assignments associated with the current object
    }

    public bool HasStationAssignments()
    {
        return AssignedStationIds?.Count > 0;
    }
}
