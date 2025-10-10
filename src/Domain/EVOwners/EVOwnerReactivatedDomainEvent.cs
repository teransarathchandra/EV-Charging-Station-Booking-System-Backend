using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

/*
 * -----------------------------------------------------------
 * File:     EVOwnerDeactivatedDomainEvent.cs
 * Purpose:  Domain event raised when an EV owner is re-activated.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
public sealed record EVOwnerReactivatedDomainEvent(string EVOwnerNIC, ObjectId ReactivatedByUserId) : IDomainEvent;
