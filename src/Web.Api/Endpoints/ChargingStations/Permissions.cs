/*
 * -----------------------------------------------------------
 * File:     Permissions.cs
 * Purpose:  Defines charging station-related permission constants for authorization.
 * Author:   Yethmi Gamage
 * Date:     04-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Web.Api.Endpoints.ChargingStations;

internal static class Permissions
{
    internal const string ChargingStationsRead = "charging-stations:read";
    internal const string ChargingStationsSearch = "charging-stations:search";
    internal const string ChargingStationsCreate = "charging-stations:create";
    internal const string ChargingStationsUpdate = "charging-stations:update";
    internal const string ChargingStationsActivate = "charging-stations:activate";
    internal const string ChargingStationsDeactivate = "charging-stations:deactivate";
    internal const string ChargingStationsManage = "charging-stations:manage";
    internal const string ChargingStationsAdmin = "charging-stations:admin";
}
