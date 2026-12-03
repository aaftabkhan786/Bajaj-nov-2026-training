
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EventCategoryController : ControllerBase
{
    private readonly EventCategoryService _eventCategoryService;

    public EventCategoryController(EventCategoryService eventCategoryService)
    {
        _eventCategoryService = eventCategoryService;
    }

    // GET: api/v1/EventCategory
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<EventCategory>>> GetAllEventCategories()
    {
        var categories =
            await _eventCategoryService.GetAllEventCategoriesAsync();

        return Ok(categories);
    }

    // GET: api/v1/EventCategory/1
    [MapToApiVersion("1.0")]
    [HttpGet("{eventCategoryId:int}")]
    public async Task<ActionResult<EventCategory>> GetEventCategoryById(
        int eventCategoryId)
    {
        var category =
            await _eventCategoryService.GetEventCategoryByIdAsync(eventCategoryId);

        if (category == null)
            return NotFound($"Event category with ID {eventCategoryId} not found.");

        return Ok(category);
    }

    // POST: api/v1/EventCategory
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<EventCategory>> Post(EventCategory category)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result =
            await _eventCategoryService.AddEventCategoryAsync(category);

        if (result <= 0)
            return BadRequest("Event category creation failed. Check OrganizationId.");

        return CreatedAtAction(
            nameof(GetEventCategoryById),
            new
            {
                version = "1.0",
                eventCategoryId = category.EventCategoryId
            },
            category
        );
    }

    // PUT: api/v1/EventCategory/1
    [MapToApiVersion("1.0")]
    [HttpPut("{eventCategoryId:int}")]
    public async Task<IActionResult> Put(
        int eventCategoryId,
        EventCategory category)
    {
        var existingCategory =
            await _eventCategoryService.GetEventCategoryByIdAsync(eventCategoryId);

        if (existingCategory == null)
            return NotFound($"Event category with ID {eventCategoryId} not found.");

        existingCategory.OrganizationId = category.OrganizationId;
        existingCategory.Name = category.Name;
        existingCategory.Description = category.Description;
        existingCategory.ColorCode = category.ColorCode;
        existingCategory.Icon = category.Icon;

        int result =
            await _eventCategoryService.UpdateEventCategoryAsync(existingCategory);

        if (result <= 0)
            return BadRequest("Event category update failed.");

        return NoContent();
    }

    // DELETE: api/v1/EventCategory/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{eventCategoryId:int}")]
    public async Task<IActionResult> Delete(int eventCategoryId)
    {
        int result =
            await _eventCategoryService.DeleteEventCategoryAsync(eventCategoryId);

        if (result <= 0)
            return NotFound($"Event category with ID {eventCategoryId} not found.");

        return NoContent();
    }
}
