/*
 * -----------------------------------------------------------
 * File:     Permissions.cs
 * Purpose:  Defines EV owner-related permission constants for authorization.
 * Author:   Dulanga Wimalagunasekara
 * Date:     10-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Web.Api.Endpoints.EVOwners;

internal static class Permissions
{
    internal const string EVOwnersAccess = "evowners:access";
    internal const string EVOwnersManage = "evowners:manage";
    internal const string EVOwnersRead = "evowners:read";
    internal const string EVOwnersUpdate = "evowners:update";
    internal const string EVOwnersActivate = "evowners:activate";
}
