/*
 * -----------------------------------------------------------
 * File:     UserRoleResponse.cs
 * Purpose:  Response model for user role data transfer.
 * Author:   Prashan Samarathunge
 * Date:     26-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Application.UserRoles.GetAll;

public sealed class UserRoleResponse
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
}
