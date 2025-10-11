/*
 * -----------------------------------------------------------
 * File:     DeactivateUserCommand.cs
 * Purpose:  Command for deactivating user accounts.
 * Author:   Prashan Samarathunge
 * Date:     30-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Users.Deactivate;

public sealed record DeactivateUserCommand(string UserId) : ICommand<bool>;
