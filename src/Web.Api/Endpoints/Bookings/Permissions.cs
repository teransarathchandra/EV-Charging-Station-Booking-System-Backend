/*
 * -----------------------------------------------------------
 * File:     Permissions.cs
 * Purpose:  Defines booking-related permission constants for authorization.
 * Author:   Teran Sarathchandra
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Web.Api.Endpoints.Bookings;

internal static class Permissions
{
    internal const string BookingsCreate = "bookings:create";
    internal const string BookingsRead = "bookings:read";
    internal const string BookingsCancel = "bookings:cancel";
    internal const string BookingsViewAll = "bookings:view-all";
    internal const string BookingsApprove = "bookings:approve";
    internal const string BookingsComplete = "bookings:complete";
    internal const string BookingsReject = "bookings:reject";
    internal const string BookingsManage = "bookings:manage";
}
