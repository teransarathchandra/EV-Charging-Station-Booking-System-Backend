using MongoDB.Bson.Serialization.Attributes;

namespace Domain.Users;

#pragma warning disable CA1054 // URI-like parameters should not be strings (MongoDB storage requires strings)

/*
 * -----------------------------------------------------------
 * File:     ExternalLogin.cs
 * Purpose:  External login information for users.
 * Author:   Prashan Samarathunge
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
public sealed class ExternalLogin
{
    [BsonElement("provider")]
    public string Provider { get; set; } = string.Empty;

    [BsonElement("providerUserId")]
    public string ProviderUserId { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("pictureUrl")]
    public string PictureUrl { get; set; } = string.Empty;

    [BsonElement("givenName")]
    public string GivenName { get; set; } = string.Empty;

    [BsonElement("familyName")]
    public string FamilyName { get; set; } = string.Empty;

    [BsonElement("isEmailVerified")]
    public bool IsEmailVerified { get; set; }

    [BsonElement("linkedAtUtc")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime LinkedAtUtc { get; set; }

    // Constructor for initializing an ExternalLogin object

    public ExternalLogin()
    {
        LinkedAtUtc = DateTime.UtcNow;
    // Initializes an ExternalLogin instance with provider details and optional user information.
    }

    public ExternalLogin(
        string provider,
        string providerUserId,
        string email,
        string? pictureUrl = null,
        string? givenName = null,
        string? familyName = null,
        bool isEmailVerified = false) : this()
    {
        Provider = provider;
        ProviderUserId = providerUserId;
        Email = email;
        PictureUrl = pictureUrl ?? string.Empty;
        GivenName = givenName ?? string.Empty;
        FamilyName = familyName ?? string.Empty;
        IsEmailVerified = isEmailVerified;
    }

    public static ExternalLogin Google(
        string googleUserId,
        string email,
        string? pictureUrl = null,
        string? givenName = null,
        string? familyName = null,
        bool isEmailVerified = false)
    {
        return new ExternalLogin(
            "Google",
            googleUserId,
            email,
            pictureUrl,
            givenName,
            familyName,
            isEmailVerified);
    }
}
#pragma warning restore CA1054
