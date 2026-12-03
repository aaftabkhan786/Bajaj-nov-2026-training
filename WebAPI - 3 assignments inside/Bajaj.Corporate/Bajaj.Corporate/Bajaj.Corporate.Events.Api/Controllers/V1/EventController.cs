
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventController : ControllerBase
{
    private readonly EventService _eventService;

    public EventController(EventService eventService)
    {
        _eventService = eventService;
    }

    // GET: api/v1/Event
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<Event>>> GetAllEvents()
    {
        var events = await _eventService.GetAllEventsAsync();

        return Ok(events);
    }

    // GET: api/v1/Event/1
    [MapToApiVersion("1.0")]
    [HttpGet("{eventId:int}")]
    public async Task<ActionResult<Event>> GetEventById(int eventId)
    {
        var corporateEvent = await _eventService.GetEventByIdAsync(eventId);

        if (corporateEvent == null)
            return NotFound($"Event with ID {eventId} not found.");

        return Ok(corporateEvent);
    }

    // POST: api/v1/Event
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<Event>> Post(Event corporateEvent)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result = await _eventService.AddEventAsync(corporateEvent);

        if (result <= 0)
            return BadRequest(
                "Event creation failed. Check OrganizationId, EventCategoryId, VenueId and OrganizerId.");

        return CreatedAtAction(
            nameof(GetEventById),
            new
            {
                version = "1.0",
                eventId = corporateEvent.EventId
            },
            corporateEvent
        );
    }

    // PUT: api/v1/Event/1
    [MapToApiVersion("1.0")]
    [HttpPut("{eventId:int}")]
    public async Task<IActionResult> Put(int eventId, Event corporateEvent)
    {
        var existingEvent = await _eventService.GetEventByIdAsync(eventId);

        if (existingEvent == null)
            return NotFound($"Event with ID {eventId} not found.");

        existingEvent.OrganizationId = corporateEvent.OrganizationId;
        existingEvent.EventCategoryId = corporateEvent.EventCategoryId;
        existingEvent.VenueId = corporateEvent.VenueId;
        existingEvent.OrganizerId = corporateEvent.OrganizerId;
        existingEvent.Title = corporateEvent.Title;
        existingEvent.Description = corporateEvent.Description;
        existingEvent.BannerUrl = corporateEvent.BannerUrl;
        existingEvent.StartDateTime = corporateEvent.StartDateTime;
        existingEvent.EndDateTime = corporateEvent.EndDateTime;
        existingEvent.RegistrationDeadline = corporateEvent.RegistrationDeadline;
        existingEvent.MaxAttendees = corporateEvent.MaxAttendees;
        existingEvent.Status = corporateEvent.Status;
        existingEvent.IsMandatory = corporateEvent.IsMandatory;

        int result = await _eventService.UpdateEventAsync(existingEvent);

        if (result <= 0)
            return BadRequest("Event update failed. Check the referenced records.");

        return NoContent();
    }

    // DELETE: api/v1/Event/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{eventId:int}")]
    public async Task<IActionResult> Delete(int eventId)
    {
        int result = await _eventService.DeleteEventAsync(eventId);

        if (result <= 0)
            return NotFound($"Event with ID {eventId} not found.");

        return NoContent();
    }
}
