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

    public EVOwner()
    {
        CreatedDate = DateTime.UtcNow;
        ExternalLogins = [];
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

    public void Deactivate(ObjectId deactivatedByUserId)
    {
        IsActive = false;
        DeactivatedDate = DateTime.UtcNow;
        DeactivatedBy = deactivatedByUserId;
        Raise(new EVOwnerDeactivatedDomainEvent(NIC, deactivatedByUserId));
    }

    public Result Reactivate(ObjectId reactivatedByUserId)
    {
        if (IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        IsActive = true;
        DeactivatedDate = null;
        DeactivatedBy = null;
        Raise(new EVOwnerReactivatedDomainEvent(NIC, reactivatedByUserId));
        
        return Result.Success();
    }

    public Result ActivateAccount()
    {
        if (IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyActive);
        }

        IsActive = true;
        DeactivatedDate = null;
        DeactivatedBy = null;
        
        return Result.Success();
    }

    public Result SelfDeactivate()
    {
        if (!IsActive)
        {
            return Result.Failure(EVOwnerErrors.AccountAlreadyDeactivated);
        }

        IsActive = false;
        DeactivatedDate = DateTime.UtcNow;
        DeactivatedBy = null; // Self-deactivation - no admin user involved
        Raise(new EVOwnerDeactivatedDomainEvent(NIC, ObjectId.Empty)); // Use ObjectId.Empty for self-deactivation
        
        return Result.Success();
    }

    public void LinkExternalLogin(ExternalLogin externalLogin)
    {
        ExternalLogins ??= [];
        ExternalLogins.RemoveAll(el => el.Provider == externalLogin.Provider);
        
        ExternalLogins.Add(externalLogin);
    }

    public void UpdateExternalLogin(ExternalLogin externalLogin)
    {
        ExternalLogins ??= [];
        ExternalLogin? existingLogin = ExternalLogins.FirstOrDefault(el => 
            el.Provider == externalLogin.Provider && el.ProviderUserId == externalLogin.ProviderUserId);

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
        }
    }

    public ExternalLogin? GetExternalLogin(string provider, string providerUserId)
    {
        return ExternalLogins?.FirstOrDefault(el => 
            el.Provider == provider && el.ProviderUserId == providerUserId);
    }

    public bool HasGoogleLogin()
    {
        return ExternalLogins?.Any(el => el.Provider == "Google") ?? false;
    }

    public bool IsProfileComplete()
    {
        return !string.IsNullOrEmpty(NIC) && !string.IsNullOrEmpty(PhoneNumber);
    }
}
