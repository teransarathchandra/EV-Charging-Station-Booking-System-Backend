/*
 * -----------------------------------------------------------
 * File:     UpdateUserCommand.cs
 * Purpose:  Command for updating user information.
 * Author:   Prashan Samarathunge
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Users.Update;

public sealed record UpdateUserCommand(
    string UserId,
    string Email,
    string FirstName,
    string LastName,
    string RoleId,
    string? Password = null
) : ICommand<bool>;
