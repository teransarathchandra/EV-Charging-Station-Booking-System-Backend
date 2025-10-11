/*
 * -----------------------------------------------------------
 * File:     GetEVOwnerByNICQuery.cs
 * Purpose:  Query for retrieving an EV owner by NIC.
 * Author:   Dulanga Wimalagunasekara
 * Date:     04-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;

namespace Application.EVOwners.GetByNIC;

public sealed record GetEvOwnerByNicQuery(string NIC) : IQuery<EVOwnerResponse>;
