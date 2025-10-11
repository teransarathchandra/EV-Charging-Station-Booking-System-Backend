/*
 * -----------------------------------------------------------
 * File:     ActivateUserCommand.cs
 * Purpose:  Command for activating user accounts.
 * Author:   Prashan Samarathunge
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Users.Activate;

public sealed record ActivateUserCommand(string UserId) : ICommand<bool>;
