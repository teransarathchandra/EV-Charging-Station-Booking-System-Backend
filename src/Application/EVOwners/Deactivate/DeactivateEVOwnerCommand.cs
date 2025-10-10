/*
 * -----------------------------------------------------------
 * File:     DeactivateEVOwnerCommand.cs
 * Purpose:  Command for deactivating EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Deactivate;

public sealed record DeactivateEVOwnerCommand(string NIC, ObjectId DeactivatedByUserId) : ICommand;
