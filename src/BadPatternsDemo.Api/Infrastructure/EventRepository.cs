using System.Collections.Concurrent;

public sealed class EventRepository(OperationDiagnostics diagnostics)
{
    private readonly ConcurrentDictionary<Guid, CreatedEvent> _events = new();

    public Task SaveAsync(CreatedEvent createdEvent, CancellationToken cancellationToken)
    {
        diagnostics.CountEventWrite();
        _events[createdEvent.EventId] = createdEvent;

        return Task.CompletedTask;
    }

    public Task SaveManyAsync(IEnumerable<CreatedEvent> createdEvents, CancellationToken cancellationToken)
    {
        foreach (var createdEvent in createdEvents)
        {
            diagnostics.CountEventWrite();
            _events[createdEvent.EventId] = createdEvent;
        }

        return Task.CompletedTask;
    }

    public Task<CreatedEvent?> GetByIdAsync(Guid eventId, CancellationToken cancellationToken)
    {
        diagnostics.CountEventRead();
        _events.TryGetValue(eventId, out var createdEvent);

        return Task.FromResult(createdEvent);
    }
}
