/*
 * -----------------------------------------------------------
 * File:     Permissions.cs
 * Purpose:  Defines user-related permission constants for authorization.
 * Author:   Prashan Samarathunge
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Web.Api.Endpoints.Users;

internal static class Permissions
{
    internal const string UsersAccess = "users:access";
    internal const string UsersRead = "users:read";
    internal const string UsersCreate = "users:create";
    internal const string UsersActivate = "users:activate";
    internal const string UsersManage = "users:manage";
}
