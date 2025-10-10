using MongoDB.Bson;
using SharedKernel;

namespace Domain.Users;

// Creates an error indicating that a user with the specified ID was not found.

/*
 * -----------------------------------------------------------
 * File:     UserErrors.cs
 * Purpose:  Defines domain errors for user-related operations.
 * Author:   Prashan Samarathunge
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
public static class UserErrors
{
    public static Error NotFound(ObjectId userId) => Error.NotFound(
        "Users.NotFound",
        $"The user with the Id = '{userId}' was not found");

    // Returns an Error indicating an unauthorized access attempt

    public static Error Unauthorized() => Error.Failure(
        "Users.Unauthorized",
        "You are not authorized to perform this action.");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "Users.NotFoundByEmail",
        "The user with the specified email was not found");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "Users.EmailNotUnique",
        "The provided email is not unique");
        
    public static readonly Error NotFoundById = Error.NotFound(
        "Users.NotFoundById",
        "The user with the specified ID was not found");
        
    public static readonly Error Forbidden = Error.Forbidden(
        "Users.Forbidden",
        "You are forbidden from accessing this resource");
        
    public static readonly Error RoleNotFound = Error.NotFound(
        "Users.RoleNotFound",
        "The user's role was not found");
        
    public static readonly Error AccountDeactivated = Error.Failure(
        "Users.AccountDeactivated",
        "This user account has been deactivated");
        
    public static readonly Error AccountAlreadyActive = Error.Conflict(
        "Users.AccountAlreadyActive",
        "This user account is already active");
        
    public static readonly Error InvalidCredentials = Error.Failure(
        "Users.InvalidCredentials",
        "The provided credentials are invalid");
}
