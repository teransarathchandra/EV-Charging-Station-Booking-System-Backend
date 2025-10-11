using MongoDB.Bson;
using SharedKernel;

namespace Domain.Users;

/*
 * -----------------------------------------------------------
 * File:     UserRegisteredDomainEvent.cs
 * Purpose:  Domain event raised when a user is registered.
 * Author:   Prashan Samarathunge
 * Date:     02-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */
public sealed record UserRegisteredDomainEvent(ObjectId UserId) : IDomainEvent;
