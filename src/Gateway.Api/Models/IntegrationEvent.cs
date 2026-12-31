namespace Gateway.Api.Models;

public enum EventStatus
{
    Received = 0,
    Processed = 1,
    Failed = 2
}

public sealed record IntegrationEvent
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string EventId { get; init; }
    public required string SourceSystem { get; init; }
    public required string EventType { get; init; }
    public required string Payload { get; init; }
    public DateTimeOffset ReceivedAtUtc { get; init; } = DateTimeOffset.UtcNow;

    public EventStatus Status { get; init; } = EventStatus.Received;


}