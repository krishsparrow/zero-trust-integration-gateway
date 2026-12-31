namespace Gateway.Api.Stores;

using Gateway.Api.Models;

public interface IEventStore
{

    Task<bool> TryAddAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
    Task<IntegrationEvent?> GetByEventIdAsync(string eventId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IntegrationEvent>> GetAllAsync(CancellationToken cancellationToken = default);

}