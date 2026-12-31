using System.ComponentModel.DataAnnotations;

namespace Gateway.Api.Contracts;

public sealed record IngestEventRequest
{
    [Required]
    [StringLength(128, MinimumLength = 1)]
    public required string EventId { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string SourceSystem { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string EventType { get; init; }

    [Required]
    [StringLength(65536, MinimumLength = 1)]
    public required string Payload { get; init; }


}