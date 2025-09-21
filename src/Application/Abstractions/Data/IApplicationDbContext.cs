using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Domain.Todos;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<EVOwner> EVOwners { get; }
    DbSet<Domain.UserRoles.UserRole> UserRoles { get; }
    DbSet<TodoItem> TodoItems { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<ChargingStation> ChargingStations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
