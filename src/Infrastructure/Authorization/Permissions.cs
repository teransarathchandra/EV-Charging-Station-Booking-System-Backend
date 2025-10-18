namespace Infrastructure.Authorization;

public static class Permissions
{
    public const string EVOwnersRead = "evowners:read";
    public const string EVOwnersUpdate = "evowners:update";
    public const string EVOwnersDashboard = "evowners:dashboard";
    public const string EVOwnersAccess = "evowners:access";
    public const string EVOwnersManage = "evowners:manage";
    public const string EVOwnersActivate = "evowners:activate";
    public const string BookingsCreate = "bookings:create";
    public const string BookingsRead = "bookings:read";
    public const string BookingsCancel = "bookings:cancel";
    public const string BookingsViewAll = "bookings:view-all";
    public const string BookingsApprove = "bookings:approve";
    public const string BookingsComplete = "bookings:complete";
    public const string BookingsManage = "bookings:manage";
    public const string ChargingStationsRead = "charging-stations:read";
    public const string ChargingStationsSearch = "charging-stations:search";
    public const string ChargingStationsCreate = "charging-stations:create";
    public const string ChargingStationsUpdate = "charging-stations:update";
    public const string ChargingStationsActivate = "charging-stations:activate";
    public const string ChargingStationsManage = "charging-stations:manage";
    public const string ChargingStationsAdmin = "charging-stations:admin";
    public const string ChargingStationsDeactivate = "charging-stations:deactivate";
    public const string ChargingStationsUpdateAvailability = "charging-stations:update-availability";
    public const string QRCodeScan = "qr-code:scan";
    public const string QRCodeVerify = "qr-code:verify";
    public const string ChargingSessionFinalize = "charging-session:finalize";
    public const string UsersRead = "users:read";
    public const string UsersAccess = "users:access";
    public const string UsersCreate = "users:create";
    public const string UsersUpdate = "users:update";
    public const string UsersDelete = "users:delete";
    public const string UsersActivate = "users:activate";
    public const string UsersManage = "users:manage";
    public const string DashboardPersonal = "dashboard:personal";
    public const string DashboardAnalytics = "dashboard:analytics";
    public const string DashboardOperational = "dashboard:operational";
    public const string DashboardAdmin = "dashboard:admin";
    public const string SystemConfig = "system:config";
    public const string SystemLogs = "system:logs";
    public const string SystemMaintenance = "system:maintenance";

    public static readonly string[] EVOwnerPermissions = 
    [
        EVOwnersRead,
        EVOwnersUpdate,
        EVOwnersDashboard,
        BookingsCreate,
        BookingsRead,
        BookingsCancel,
        ChargingStationsRead,
        ChargingStationsSearch,
        DashboardPersonal
    ];

    public static readonly string[] StationOperatorPermissions = 
    [
        EVOwnersRead,
        ChargingStationsRead,
        ChargingStationsSearch,
        ChargingStationsUpdate,
        ChargingStationsUpdateAvailability,
        BookingsViewAll,
        BookingsApprove,
        BookingsRead,
        BookingsManage,
        QRCodeScan,
        QRCodeVerify,
        ChargingSessionFinalize,
        DashboardAnalytics,
        DashboardOperational,
        UsersRead,
        BookingsComplete
    ];

    public static readonly string[] BackofficePermissions = 
    [
        EVOwnersRead,
        EVOwnersUpdate,
        EVOwnersAccess,
        EVOwnersManage,
        EVOwnersActivate,
        BookingsRead,
        BookingsCreate,
        BookingsCancel,
        BookingsViewAll,
        BookingsApprove,
        BookingsComplete,
        BookingsManage,
        ChargingStationsRead,
        ChargingStationsSearch,
        ChargingStationsCreate,
        ChargingStationsUpdate,
        ChargingStationsActivate,
        ChargingStationsManage,
        ChargingStationsAdmin,
        ChargingStationsDeactivate,
        UsersRead,
        UsersAccess,
        UsersCreate,
        UsersUpdate,
        UsersDelete,
        UsersActivate,
        UsersManage,
        DashboardPersonal,
        DashboardAnalytics,
        DashboardOperational,
        DashboardAdmin,
        SystemConfig,
        SystemLogs,
        SystemMaintenance
    ];
}
