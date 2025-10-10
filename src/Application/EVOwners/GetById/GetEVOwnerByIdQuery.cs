/*
 * -----------------------------------------------------------
 * File:     GetEVOwnerByIdQuery.cs
 * Purpose:  Query for retrieving an EV owner by ID.
 * Author:   Dulanga Wimalagunasekara
 * Date:     07-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.EVOwners.GetById;

public sealed record GetEVOwnerByIdQuery(string NIC) : IQuery<EVOwnerResponse>;
