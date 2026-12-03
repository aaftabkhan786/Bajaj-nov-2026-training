
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventRegistrationController : ControllerBase
{
    private readonly EventRegistrationService _eventRegistrationService;

    public EventRegistrationController(
        EventRegistrationService eventRegistrationService)
    {
        _eventRegistrationService = eventRegistrationService;
    }

    // GET: api/v1/EventRegistration
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<EventRegistration>>> GetAllEventRegistrations()
    {
        var registrations =
            await _eventRegistrationService.GetAllEventRegistrationsAsync();

        return Ok(registrations);
    }

    // GET: api/v1/EventRegistration/1
    [MapToApiVersion("1.0")]
    [HttpGet("{eventRegistrationId:int}")]
    public async Task<ActionResult<EventRegistration>> GetEventRegistrationById(
        int eventRegistrationId)
    {
        var registration =
            await _eventRegistrationService.GetEventRegistrationByIdAsync(
                eventRegistrationId);

        if (registration == null)
            return NotFound(
                $"Event registration with ID {eventRegistrationId} not found.");

        return Ok(registration);
    }

    // POST: api/v1/EventRegistration
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<EventRegistration>> Post(
        EventRegistration registration)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result =
            await _eventRegistrationService.AddEventRegistrationAsync(registration);

        if (result <= 0)
            return BadRequest(
                "Registration failed. Check EventId and EmployeeId.");

        return CreatedAtAction(
            nameof(GetEventRegistrationById),
            new
            {
                version = "1.0",
                eventRegistrationId = registration.EventRegistrationId
            },
            registration
        );
    }

    // PUT: api/v1/EventRegistration/1
    [MapToApiVersion("1.0")]
    [HttpPut("{eventRegistrationId:int}")]
    public async Task<IActionResult> Put(
        int eventRegistrationId,
        EventRegistration registration)
    {
        var existingRegistration =
            await _eventRegistrationService.GetEventRegistrationByIdAsync(
                eventRegistrationId);

        if (existingRegistration == null)
            return NotFound(
                $"Event registration with ID {eventRegistrationId} not found.");

        existingRegistration.EventId = registration.EventId;
        existingRegistration.EmployeeId = registration.EmployeeId;
        existingRegistration.Status = registration.Status;
        existingRegistration.CheckInTime = registration.CheckInTime;

        int result =
            await _eventRegistrationService.UpdateEventRegistrationAsync(
                existingRegistration);

        if (result <= 0)
            return BadRequest("Event registration update failed.");

        return NoContent();
    }

    // DELETE: api/v1/EventRegistration/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{eventRegistrationId:int}")]
    public async Task<IActionResult> Delete(int eventRegistrationId)
    {
        int result =
            await _eventRegistrationService.DeleteEventRegistrationAsync(
                eventRegistrationId);

        if (result <= 0)
            return NotFound(
                $"Event registration with ID {eventRegistrationId} not found.");

        return NoContent();
    }
}
