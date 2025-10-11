/*
 * -----------------------------------------------------------
 * File:     EVOwnerResponse.cs
 * Purpose:  Response model for EV owner data transfer.
 * Author:   Dulanga Wimalagunasekara
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;

namespace Application.EVOwners.GetById;

public sealed record EVOwnerResponse
{
    public string NIC { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    public DateTime CreatedDate { get; init; }

    public DateTime? DeactivatedDate { get; init; }

    public ObjectId? DeactivatedBy { get; init; }

    public string FullName { get; init; } = string.Empty;

    public bool IsProfileComplete { get; init; }
}
