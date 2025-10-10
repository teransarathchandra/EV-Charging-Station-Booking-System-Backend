/*
 * -----------------------------------------------------------
 * File:     UpdateEVOwnerCommand.cs
 * Purpose:  Command for updating EV owner information.
 * Author:   Dulanga Wimalagunasekara
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.EVOwners.Update;

public sealed record UpdateEVOwnerCommand(
    string CurrentNIC,
    string NIC,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber) : ICommand;
