/*
 * -----------------------------------------------------------
 * File:     EVOwnerDeactivatedDomainEvent.cs
 * Purpose:  Domain event raised when an EV owner is deactivated.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerDeactivatedDomainEvent(string EVOwnerNIC, ObjectId DeactivatedByUserId) : IDomainEvent;
