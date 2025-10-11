using SharedKernel;

namespace Domain.EVOwners;

/*
 * -----------------------------------------------------------
 * File:     EVOwnerDeactivatedDomainEvent.cs
 * Purpose:  Domain event raised when an EV owner is deleted.
 * Author:   Dulanga Wimalagunasekara
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
public sealed record EVOwnerDeletedDomainEvent(string EVOwnerNIC) : IDomainEvent;
