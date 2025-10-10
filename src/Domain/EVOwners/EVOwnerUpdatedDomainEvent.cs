/*
 * -----------------------------------------------------------
 * File:     EVOwnerUpdatedDomainEvent.cs
 * Purpose:  Domain event raised when an EV owner is updated.
 * Author:   Dulanga Wimalagunasekara
 * Date:     08-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerUpdatedDomainEvent(string EVOwnerNIC) : IDomainEvent;
