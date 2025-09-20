using MongoDB.Bson;
using SharedKernel;

namespace Domain.EVOwners;

public static class EVOwnerErrors
{
    public static Error NotFound(ObjectId evOwnerId) => Error.NotFound(
        "EVOwners.NotFound",
        $"The EV owner with the Id = '{evOwnerId}' was not found");

    public static Error NotFoundByNIC(string nic) => Error.NotFound(
        "EVOwners.NotFoundByNIC",
        $"The EV owner with the NIC = '{nic}' was not found");

    public static readonly Error NICNotUnique = Error.Conflict(
        "EVOwners.NICNotUnique",
        "The provided NIC is already registered");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "EVOwners.EmailNotUnique",
        "The provided email is already registered");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "EVOwners.NotFoundByEmail",
        "The EV owner with the specified email was not found");

    public static readonly Error AccountDeactivated = Error.Failure(
        "EVOwners.AccountDeactivated",
        "This EV owner account has been deactivated");
        
    public static readonly Error RoleNotFound = Error.NotFound(
        "EVOwners.RoleNotFound",
        "The EV owner's role was not found");
}