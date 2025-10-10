/*
 * -----------------------------------------------------------
 * File:     EVOwnerRegisteredDomainEvent.cs
 * Purpose:  Domain event raised when an EV owner is registered.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using SharedKernel;

namespace Domain.EVOwners;

public sealed record EVOwnerRegisteredDomainEvent(string EVOwnerNIC) : IDomainEvent;
