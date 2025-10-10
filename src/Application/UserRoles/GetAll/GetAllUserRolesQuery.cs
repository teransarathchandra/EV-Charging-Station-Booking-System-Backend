/*
 * -----------------------------------------------------------
 * File:     GetAllUserRolesQuery.cs
 * Purpose:  Query for retrieving all user roles.
 * Author:   Prashan Samarathunge
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.UserRoles.GetAll;

public sealed record GetAllUserRolesQuery() : IQuery<IReadOnlyList<UserRoleResponse>>;
