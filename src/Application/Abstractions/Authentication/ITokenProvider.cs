using Domain.EVOwners;
using Domain.Users;

namespace Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string Create(User user);
    string Create(EVOwner evOwner);
}
