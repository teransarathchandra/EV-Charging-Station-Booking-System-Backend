using Application.Abstractions.Data;
using Domain.Bookings;
using Domain.ChargingStations;
using Domain.EVOwners;
using Domain.Users;
using Infrastructure.DomainEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SharedKernel;

namespace Infrastructure.Database;

// Initializes the ApplicationDbContext with options and a domain events dispatcher for database operations.

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    IDomainEventsDispatcher domainEventsDispatcher)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users { get; set; }

    public DbSet<EVOwner> EVOwners { get; set; }

    public DbSet<Domain.UserRoles.UserRole> UserRoles { get; set; }
    

    public DbSet<Booking> Bookings { get; set; }

    public DbSet<ChargingStation> ChargingStations { get; set; }

    // Configures the entity model during database context creation.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    // Overrides SaveChangesAsync to asynchronously save all changes to the database.
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Normalize owned value objects prior to persistence to avoid null embeddings.
        foreach (EntityEntry<ChargingStation> entry in ChangeTracker.Entries<ChargingStation>())
        {
            entry.Entity.EnsureOwnedCollectionsAreValid();
        }

        // When should you publish domain events?
        //
        // 1. BEFORE calling SaveChangesAsync
        //     - domain events are part of the same transaction
        //     - immediate consistency
        // 2. AFTER calling SaveChangesAsync
        //     - domain events are a separate transaction
        //     - eventual consistency
        //     - handlers can fail

        int result = await base.SaveChangesAsync(cancellationToken);

        await PublishDomainEventsAsync();

        return result;
    // Publishes all accumulated domain events asynchronously.
    }

    private async Task PublishDomainEventsAsync()
    {
        // Collects domain events from tracked Entity instances in the change tracker
        var domainEvents = ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                List<IDomainEvent> domainEvents = entity.DomainEvents;

                entity.ClearDomainEvents();

                return domainEvents;
            })
            .ToList();

        await domainEventsDispatcher.DispatchAsync(domainEvents);
    }
}
