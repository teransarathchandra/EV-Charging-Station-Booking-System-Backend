/*
 * -----------------------------------------------------------
 * File:     UserRegisteredDomainEventHandler.cs
 * Purpose:  Handles domain events for user registration.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Domain.Users;
using SharedKernel;

namespace Application.Users.Register;

// Handles the UserRegisteredDomainEvent when a user registration occurs

internal sealed class UserRegisteredDomainEventHandler : IDomainEventHandler<UserRegisteredDomainEvent>
{
    public Task Handle(UserRegisteredDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
