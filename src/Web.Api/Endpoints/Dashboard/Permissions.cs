/*
 * -----------------------------------------------------------
 * File:     Permissions.cs
 * Purpose:  Defines dashboard-related permission constants for authorization.
 * Author:   Teran Sarathchandra
 * Date:     22-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Web.Api.Endpoints.Dashboard;

internal static class Permissions
{
    internal const string DashboardPersonal = "dashboard:personal";
    internal const string DashboardAnalytics = "dashboard:analytics";
    internal const string DashboardOperational = "dashboard:operational";
    internal const string DashboardAdmin = "dashboard:admin";
}
