
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventFeedbackController : ControllerBase
{
    private readonly EventFeedbackService _eventFeedbackService;

    public EventFeedbackController(EventFeedbackService eventFeedbackService)
    {
        _eventFeedbackService = eventFeedbackService;
    }

    // GET: api/v1/EventFeedback
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<EventFeedback>>> GetAllEventFeedbacks()
    {
        var feedbacks =
            await _eventFeedbackService.GetAllEventFeedbacksAsync();

        return Ok(feedbacks);
    }

    // GET: api/v1/EventFeedback/1
    [MapToApiVersion("1.0")]
    [HttpGet("{eventFeedbackId:int}")]
    public async Task<ActionResult<EventFeedback>> GetEventFeedbackById(
        int eventFeedbackId)
    {
        var feedback =
            await _eventFeedbackService.GetEventFeedbackByIdAsync(eventFeedbackId);

        if (feedback == null)
            return NotFound(
                $"Event feedback with ID {eventFeedbackId} not found.");

        return Ok(feedback);
    }

    // POST: api/v1/EventFeedback
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<EventFeedback>> Post(EventFeedback feedback)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result =
            await _eventFeedbackService.AddEventFeedbackAsync(feedback);

        if (result <= 0)
            return BadRequest(
                "Feedback submission failed. Check EventId and EmployeeId.");

        return CreatedAtAction(
            nameof(GetEventFeedbackById),
            new
            {
                version = "1.0",
                eventFeedbackId = feedback.EventFeedbackId
            },
            feedback
        );
    }

    // PUT: api/v1/EventFeedback/1
    [MapToApiVersion("1.0")]
    [HttpPut("{eventFeedbackId:int}")]
    public async Task<IActionResult> Put(
        int eventFeedbackId,
        EventFeedback feedback)
    {
        var existingFeedback =
            await _eventFeedbackService.GetEventFeedbackByIdAsync(eventFeedbackId);

        if (existingFeedback == null)
            return NotFound(
                $"Event feedback with ID {eventFeedbackId} not found.");

        existingFeedback.EventId = feedback.EventId;
        existingFeedback.EmployeeId = feedback.EmployeeId;
        existingFeedback.Rating = feedback.Rating;
        existingFeedback.Comments = feedback.Comments;

        int result =
            await _eventFeedbackService.UpdateEventFeedbackAsync(existingFeedback);

        if (result <= 0)
            return BadRequest("Event feedback update failed.");

        return NoContent();
    }

    // DELETE: api/v1/EventFeedback/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{eventFeedbackId:int}")]
    public async Task<IActionResult> Delete(int eventFeedbackId)
    {
        int result =
            await _eventFeedbackService.DeleteEventFeedbackAsync(eventFeedbackId);

        if (result <= 0)
            return NotFound(
                $"Event feedback with ID {eventFeedbackId} not found.");

        return NoContent();
    }
}
