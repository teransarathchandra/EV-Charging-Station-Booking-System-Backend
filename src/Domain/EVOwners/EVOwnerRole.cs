/*
 * -----------------------------------------------------------
 * File:     EVOwnerRole.cs
 * Purpose:  Defines role constants for EV owners.
 * Author:   Dulanga Wimalagunasekara
 * Date:     01-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Domain.EVOwners;

public enum EVOwnerRole
{
    EVOwner = 0
}

public static class EVOwnerRoleNames
{
    public const string EVOwner = nameof(EVOwnerRole.EVOwner);
}
