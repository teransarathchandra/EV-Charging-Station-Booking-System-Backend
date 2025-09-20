using Domain.Users;
using MongoDB.Bson;

namespace Application.Users.GetByEmail;

public sealed record UserResponse
{
    public ObjectId Id { get; init; }

    public string Email { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public UserRole Role { get; init; }
}
