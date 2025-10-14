/*
 * -----------------------------------------------------------
 * File:     EVOwnerErrors.cs
 * Purpose:  Defines domain errors for EV owner-related operations.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

// Returns an Error indicating that the specified EV owner was not found based on the provided ObjectId

public static class EVOwnerErrors
{
    public static Error NotFound(ObjectId evOwnerId) => Error.NotFound(
        "EVOwners.NotFound",
        $"The EV owner with the Id = '{evOwnerId}' was not found");

    // Returns an Error indicating a NIC was not found.

    public static Error NotFoundByNIC(string nic) => Error.NotFound(
        "EVOwners.NotFoundByNIC",
        $"The EV owner with the NIC = '{nic}' was not found");

    public static readonly Error NICNotUnique = Error.Conflict(
        "EVOwners.NICNotUnique",
        "The provided NIC is already registered");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "EVOwners.EmailNotUnique",
        "The provided email is already registered");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "EVOwners.NotFoundByEmail",
        "The EV owner with the specified email was not found");

    public static readonly Error AccountDeactivated = Error.Failure(
        "EVOwners.AccountDeactivated",
        "This EV owner account has been deactivated");
        
    public static readonly Error AccountAlreadyActive = Error.Conflict(
        "EVOwners.AccountAlreadyActive",
        "This EV owner account is already active");
        
    public static readonly Error AccountAlreadyDeactivated = Error.Conflict(
        "EVOwners.AccountAlreadyDeactivated",
        "This EV owner account is already deactivated");
        
    public static readonly Error CannotDeleteWithActiveBookings = Error.Conflict(
        "EVOwners.CannotDeleteWithActiveBookings",
        "Cannot delete EV owner with active bookings");
        
    public static readonly Error Unauthorized = Error.Forbidden(
        "EVOwners.Unauthorized",
        "You are not authorized to access this EV owner's data");

    public static readonly Error InvalidPassword = Error.Failure(
        "EVOwners.InvalidPassword",
        "The current password provided is incorrect");
}
