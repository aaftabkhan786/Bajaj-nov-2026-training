
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventSessionController : ControllerBase
{
    private readonly EventSessionService _eventSessionService;

    public EventSessionController(EventSessionService eventSessionService)
    {
        _eventSessionService = eventSessionService;
    }

    // GET: api/v1/EventSession
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<EventSession>>> GetAllEventSessions()
    {
        var sessions =
            await _eventSessionService.GetAllEventSessionsAsync();

        return Ok(sessions);
    }

    // GET: api/v1/EventSession/1
    [MapToApiVersion("1.0")]
    [HttpGet("{eventSessionId:int}")]
    public async Task<ActionResult<EventSession>> GetEventSessionById(
        int eventSessionId)
    {
        var session =
            await _eventSessionService.GetEventSessionByIdAsync(eventSessionId);

        if (session == null)
            return NotFound($"Event session with ID {eventSessionId} not found.");

        return Ok(session);
    }

    // POST: api/v1/EventSession
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<EventSession>> Post(EventSession eventSession)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result =
            await _eventSessionService.AddEventSessionAsync(eventSession);

        if (result <= 0)
            return BadRequest("Event session creation failed. Check EventId.");

        return CreatedAtAction(
            nameof(GetEventSessionById),
            new
            {
                version = "1.0",
                eventSessionId = eventSession.EventSessionId
            },
            eventSession
        );
    }

    // PUT: api/v1/EventSession/1
    [MapToApiVersion("1.0")]
    [HttpPut("{eventSessionId:int}")]
    public async Task<IActionResult> Put(
        int eventSessionId,
        EventSession eventSession)
    {
        var existingSession =
            await _eventSessionService.GetEventSessionByIdAsync(eventSessionId);

        if (existingSession == null)
            return NotFound($"Event session with ID {eventSessionId} not found.");

        existingSession.EventId = eventSession.EventId;
        existingSession.Title = eventSession.Title;
        existingSession.Description = eventSession.Description;
        existingSession.SpeakerName = eventSession.SpeakerName;
        existingSession.StartTime = eventSession.StartTime;
        existingSession.EndTime = eventSession.EndTime;
        existingSession.RoomOrTrack = eventSession.RoomOrTrack;

        int result =
            await _eventSessionService.UpdateEventSessionAsync(existingSession);

        if (result <= 0)
            return BadRequest("Event session update failed. Check EventId.");

        return NoContent();
    }

    // DELETE: api/v1/EventSession/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{eventSessionId:int}")]
    public async Task<IActionResult> Delete(int eventSessionId)
    {
        int result =
            await _eventSessionService.DeleteEventSessionAsync(eventSessionId);

        if (result <= 0)
            return NotFound($"Event session with ID {eventSessionId} not found.");

        return NoContent();
    }
}
