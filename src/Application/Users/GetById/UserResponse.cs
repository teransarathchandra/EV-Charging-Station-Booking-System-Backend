/*
 * -----------------------------------------------------------
 * File:     UserResponse.cs
 * Purpose:  Response model for user data transfer.
 * Author:   Prashan Samarathunge
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;

namespace Application.Users.GetById;

public sealed record UserResponse
{
    public ObjectId Id { get; init; }

    public string Email { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;
}
