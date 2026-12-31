using Gateway.Api.Contracts;

  
using Gateway.Api.Models;

  
using Gateway.Api.Stores;

  
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EventsController : ControllerBase
{
    private readonly IEventStore _eventStore;

public EventsController(IEventStore eventStore)
    {
        _eventStore = eventStore;
    }

[HttpPost]
    public async Task<IActionResult> Ingest(
        [FromBody] IngestEventRequest request,
        CancellationToken cancellationToken)
    {
        var integrationEvent = new IntegrationEvent
        {
            EventId = request.EventId,
            SourceSystem = request.SourceSystem,
            EventType = request.EventType,
            Payload = request.Payload
        };

        var added = await _eventStore.TryAddAsync(integrationEvent, cancellationToken);
        if (!added)
        {
            return Conflict(new { message = $"Event '{request.EventId}' already exists." });
        }

        return CreatedAtAction(
            nameof(GetByEventId),
            new { eventId = integrationEvent.EventId },
            integrationEvent);
    }


    [HttpGet("{eventId}")]
    public async Task<IActionResult> GetByEventId(
        string eventId,
        CancellationToken cancellationToken)
    {
        var integrationEvent = await _eventStore.GetByEventIdAsync(eventId, cancellationToken);
        if (integrationEvent is null)
        {
            return NotFound();
        }

        return Ok(integrationEvent);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var events = await _eventStore.GetAllAsync(cancellationToken);
        return Ok(events);
    }


}