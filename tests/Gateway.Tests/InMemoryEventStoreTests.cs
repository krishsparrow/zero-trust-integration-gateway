using Gateway.Api.Models;
using Gateway.Api.Stores;

namespace Gateway.Tests;

public sealed class InMemoryEventStoreTests
{

    // Fresh store per test (xUnit creates a new class instance for every [Fact]; never make this static)
    private readonly InMemoryEventStore _store = new();

    [Fact]
    public async Task TryAddAsync_NewEvent_ReturnsTrueAndCanBeRetrieved()
    {
        // TODO: Arrange - create a new InMemoryEventStore and an IntegrationEvent
        var integrationEvent   = new IntegrationEvent
        {
            EventId = "ORD-1",
            SourceSystem =  "ERP",
            EventType = "OrderCreated",
            Payload = "{}"


        };
        // TODO: Act     - call TryAddAsync, then GetByEventIdAsync
        var added = await _store.TryAddAsync(integrationEvent);
        var found = await _store.GetByEventIdAsync("ORD-1");

        // TODO: Assert  - added is true, found is not null, and found.EventId matches
        Assert.True(added);
        Assert.NotNull(found);
        Assert.Equal("ORD-1", found.EventId);
    }

    [Fact]
    public async Task TryAddAsync_DuplicateEventId_ReturnsFalse()
    {
        // TODO: Arrange - create store and two events with the same EventId
        var firstEvent   = new IntegrationEvent
        {
            EventId = "ORD-1",
            SourceSystem =  "ERP",
            EventType = "OrderCreated",
            Payload = "{}"


        };
        var secondEvent = new IntegrationEvent
        {
            EventId = "ORD-1",
            SourceSystem = "ERP",
            EventType = "OrderCreated",
            Payload = "{}"
        };
        // TODO: Act     - call TryAddAsync twice
        var firstAdded = await _store.TryAddAsync(firstEvent);
        var secondAdded = await _store.TryAddAsync(secondEvent);

        // TODO: Assert  - first is true, second is false, and GetAllAsync has only 1 item (Assert.Single)
        Assert.True(firstAdded);
        Assert.False(secondAdded);
        var all = await _store.GetAllAsync();
        Assert.Single(all);
    }

    [Fact]
    public async Task GetByEventIdAsync_MissingEvent_ReturnsNull()
    {
        // TODO: Act     - call GetByEventIdAsync("DOES-NOT-EXIST")
        var allEvents = await _store.GetByEventIdAsync("DOES-NOT-EXIST");
        // TODO: Assert  - result is null (Assert.Null)
        Assert.Null(allEvents);
    }
}
