/*
 * -----------------------------------------------------------
 * File:     EVOwner.cs
 * Purpose:  Domain entity representing electric vehicle owners.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SharedKernel;
using System.ComponentModel.DataAnnotations;
using Domain.Users;

namespace Domain.EVOwners;

public sealed class EVOwner : Entity
{
    [BsonId]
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

    [BsonElement("externalLogins")]
    public List<ExternalLogin>? ExternalLogins { get; set; }

    // Initializes a new instance of the EVOwner class.

    public EVOwner()
    {
        CreatedDate = DateTime.UtcNow;
        ExternalLogins = [];
    // Constructor to initialize an EVOwner object with personal and contact details
    }

    public EVOwner(string nic, string firstName, string lastName, string email, string phoneNumber, string passwordHash) : this()
    {
        NIC = nic;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
    // Creates a new EVOwner instance from external login details including first name, last name, and email
    }

    public static EVOwner CreateFromExternalLogin(string firstName, string lastName, string email) 
    {
        var evOwner = new EVOwner
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            NIC = string.Empty,
            PhoneNumber = string.Empty,
            PasswordHash = string.Empty
        };
        
        return evOwner;
    }

    public string FullName => $"{FirstName} {LastName}";

    // Deactivates the object, recording the user who performed the deactivation

    public void Deactivate(ObjectId deactivatedByUserId)
    {
        IsActive = false;
        DeactivatedDate = DateTime.UtcNow;
        DeactivatedBy = deactivatedByUserId;
        Raise(new EVOwnerDeactivatedDomainEvent(NIC, deactivatedByUserId));
    // Reactivates the current entity, recording the user who performed the reactivation
    }

    public Result Reactivate(ObjectId reactivatedByUserId)
    {
        // Checks if the current object or process is active before executing subsequent code
        if (IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        IsActive = true;
        DeactivatedDate = null;
        DeactivatedBy = null;
        Raise(new EVOwnerReactivatedDomainEvent(NIC, reactivatedByUserId));
        
        return Result.Success();
    // Activates the user account and returns the result of the operation
    }

    public Result ActivateAccount()
    {
        // Checks if the current object or feature is active before executing subsequent code
        if (IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        IsActive = true;
        DeactivatedDate = null;
        DeactivatedBy = null;
        
        return Result.Success();
    // Initiates the self-deactivation process and returns the result.
    }

    public Result SelfDeactivate()
    {
        // Checks if the current object or process is not active before proceeding
        if (!IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyDeactivated);
        }

        IsActive = false;
        DeactivatedDate = DateTime.UtcNow;
        DeactivatedBy = null; // Self-deactivation - no admin user involved
        Raise(new EVOwnerDeactivatedDomainEvent(NIC, ObjectId.Empty)); // Use ObjectId.Empty for self-deactivation
        
        return Result.Success();
    // Links an external login to the current user account
    }

    public void LinkExternalLogin(ExternalLogin externalLogin)
    {
        ExternalLogins ??= [];
        ExternalLogins.RemoveAll(el => el.Provider == externalLogin.Provider);
        
        ExternalLogins.Add(externalLogin);
    // Updates the external login information for a user in the system
    }

    public void UpdateExternalLogin(ExternalLogin externalLogin)
    {
        ExternalLogins ??= [];
        ExternalLogin? existingLogin = ExternalLogins.FirstOrDefault(el => 
            el.Provider == externalLogin.Provider && el.ProviderUserId == externalLogin.ProviderUserId);

        // Checks if an existing login object is not null before proceeding

        if (existingLogin is not null)
        {
            existingLogin.Email = externalLogin.Email;
            existingLogin.PictureUrl = externalLogin.PictureUrl;
            existingLogin.GivenName = externalLogin.GivenName;
            existingLogin.FamilyName = externalLogin.FamilyName;
            existingLogin.IsEmailVerified = externalLogin.IsEmailVerified;
            existingLogin.LinkedAtUtc = DateTime.UtcNow;
        }
        else
        {
            LinkExternalLogin(externalLogin);
        // Retrieves an external login record matching the specified provider and user ID.
        }
    }

    public ExternalLogin? GetExternalLogin(string provider, string providerUserId)
    {
        return ExternalLogins?.FirstOrDefault(el => 
            el.Provider == provider && el.ProviderUserId == providerUserId);
    // Checks if Google login option is available or enabled
    }

    public bool HasGoogleLogin()
    {
        return ExternalLogins?.Any(el => el.Provider == "Google") ?? false;
    // Checks whether the user profile has all required information completed
    }

    public bool IsProfileComplete()
    {
        return !string.IsNullOrEmpty(NIC) && !string.IsNullOrEmpty(PhoneNumber);
    }
}
