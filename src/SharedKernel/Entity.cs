namespace SharedKernel;

public abstract class Entity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public List<IDomainEvent> DomainEvents => [.. _domainEvents];

    // Clears all domain events from the current object instance

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    // Raises a domain event to notify subscribers of the occurrence.
    }

    public void Raise(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}
