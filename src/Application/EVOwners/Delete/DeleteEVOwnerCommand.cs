/*
 * -----------------------------------------------------------
 * File:     DeleteEVOwnerCommand.cs
 * Purpose:  Command for deleting EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     06-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.EVOwners.Delete;

public sealed record DeleteEVOwnerCommand(string NIC) : ICommand;
