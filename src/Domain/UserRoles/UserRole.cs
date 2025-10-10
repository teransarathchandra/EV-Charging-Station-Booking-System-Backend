using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Domain.UserRoles;

/*
 * -----------------------------------------------------------
 * File:     UserRole.cs
 * Purpose:  Domain entity representing electric vehicle owners.
 * Author:   Prashan Samarathunge
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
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

    // Initializes a new instance of the UserRole class.

    public UserRole()
    {
        Id = ObjectId.GenerateNewId();
        CreatedDate = DateTime.UtcNow;
    // Initializes a UserRole instance with specified name and description, calling the parameterless constructor first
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
    // Creates and returns a new backoffice user role instance
    }

    public static UserRole CreateBackofficeRole() => new(RoleNames.Backoffice, "Back office user with access to system administration functions");

    // Creates and returns a UserRole representing a station operator.

    public static UserRole CreateStationOperatorRole() => new(RoleNames.StationOperator, "Station operator with limited access for managing charging station operations");

    // Deactivates the current object or component.

    public void Deactivate()
    {
        IsActive = false;
    // Activates the current object or process and returns the result of the activation.
    }

    public Result Activate()
    {
        // Checks if the current object or process is active before proceeding
        if (IsActive)
        {
            return Result.Failure(Error.Conflict("UserRole.AlreadyActive", "This role is already active"));
        }

        IsActive = true;
        return Result.Success();
    // Updates the description property with the provided string value
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    // Checks if the current context is a backoffice environment
    }

    public bool IsBackoffice() => Name == RoleNames.Backoffice;
    
    // Checks if the current user has station operator privileges
    
    public bool IsStationOperator() => Name == RoleNames.StationOperator;
}
