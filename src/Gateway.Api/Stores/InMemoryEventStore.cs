namespace Gateway.Api.Stores;

using System.Collections.Concurrent;
using Gateway.Api.Models;

public sealed class InMemoryEventStore : IEventStore
{
    
private readonly ConcurrentDictionary<string, IntegrationEvent> _events = new(StringComparer.Ordinal);

public Task<bool> TryAddAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var added = _events.TryAdd(integrationEvent.EventId,integrationEvent);
        return Task.FromResult(added);
    }

public Task<IntegrationEvent?> GetByEventIdAsync(string eventId, CancellationToken cancellationToken = default)
    {

        cancellationToken.ThrowIfCancellationRequested();
        _events.TryGetValue(eventId, out var integrationEvent);
        return Task.FromResult(integrationEvent);

    }

public Task<IReadOnlyList<IntegrationEvent>> GetAllAsync(CancellationToken cancellationToken = default)
{
    cancellationToken.ThrowIfCancellationRequested();
    IReadOnlyList<IntegrationEvent> snapshot = _events.Values.ToList();
    return Task.FromResult(snapshot);
}





}