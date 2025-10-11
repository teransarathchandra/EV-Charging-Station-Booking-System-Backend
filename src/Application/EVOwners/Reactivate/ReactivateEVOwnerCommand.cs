/*
 * -----------------------------------------------------------
 * File:     ReactivateEVOwnerCommand.cs
 * Purpose:  Command for reactivating EV owner accounts.
 * Author:   Dulanga Wimalagunasekara
 * Date:     09-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.EVOwners.Reactivate;

public sealed record ReactivateEVOwnerCommand(string NIC, ObjectId ReactivatedByUserId) : ICommand;
