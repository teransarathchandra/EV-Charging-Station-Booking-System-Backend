namespace Domain.Users;

/// <summary>
/// Represents the different roles a user can have in the system
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Back office administrative user with full system access
    /// </summary>
    Backoffice = 0,
    
    /// <summary>
    /// Charging station operator with limited access to manage stations
    /// </summary>
    StationOperator = 1
}
