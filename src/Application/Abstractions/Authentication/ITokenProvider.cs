using Domain.EVOwners;
using Domain.Users;

namespace Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string Create(User user, string roleName);
    string Create(EVOwner evOwner, string roleName);
}
