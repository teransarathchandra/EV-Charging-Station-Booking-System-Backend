/*
 * -----------------------------------------------------------
 * File:     RegisterEVOwnerCommand.cs
 * Purpose:  Command for registering new EV owners.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.EVOwners.Register;

public sealed record RegisterEVOwnerCommand(
    string NIC,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Password)
    : ICommand<string>;
