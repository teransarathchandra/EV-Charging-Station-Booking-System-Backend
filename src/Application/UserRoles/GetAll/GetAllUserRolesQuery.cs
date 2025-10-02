using Application.Abstractions.Messaging;

namespace Application.UserRoles.GetAll;

public sealed record GetAllUserRolesQuery() : IQuery<IReadOnlyList<UserRoleResponse>>;