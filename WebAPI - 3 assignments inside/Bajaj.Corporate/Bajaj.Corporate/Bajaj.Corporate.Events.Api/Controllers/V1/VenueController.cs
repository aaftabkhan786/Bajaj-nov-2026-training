
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class VenueController : ControllerBase
{
    private readonly VenueService _venueService;

    public VenueController(VenueService venueService)
    {
        _venueService = venueService;
    }

    // GET: api/v1/Venue
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<Venue>>> GetAllVenues()
    {
        var venues = await _venueService.GetAllVenuesAsync();

        return Ok(venues);
    }

    // GET: api/v1/Venue/1
    [MapToApiVersion("1.0")]
    [HttpGet("{venueId:int}")]
    public async Task<ActionResult<Venue>> GetVenueById(int venueId)
    {
        var venue = await _venueService.GetVenueByIdAsync(venueId);

        if (venue == null)
            return NotFound($"Venue with ID {venueId} not found.");

        return Ok(venue);
    }

    // POST: api/v1/Venue
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<Venue>> Post(Venue venue)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result = await _venueService.AddVenueAsync(venue);

        if (result <= 0)
            return BadRequest("Venue creation failed. Check OrganizationId.");

        return CreatedAtAction(
            nameof(GetVenueById),
            new
            {
                version = "1.0",
                venueId = venue.VenueId
            },
            venue
        );
    }

    // PUT: api/v1/Venue/1
    [MapToApiVersion("1.0")]
    [HttpPut("{venueId:int}")]
    public async Task<IActionResult> Put(int venueId, Venue venue)
    {
        var existingVenue = await _venueService.GetVenueByIdAsync(venueId);

        if (existingVenue == null)
            return NotFound($"Venue with ID {venueId} not found.");

        existingVenue.OrganizationId = venue.OrganizationId;
        existingVenue.Name = venue.Name;
        existingVenue.LocationType = venue.LocationType;
        existingVenue.AddressOrLink = venue.AddressOrLink;
        existingVenue.MaxCapacity = venue.MaxCapacity;

        int result = await _venueService.UpdateVenueAsync(existingVenue);

        if (result <= 0)
            return BadRequest("Venue update failed.");

        return NoContent();
    }

    // DELETE: api/v1/Venue/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{venueId:int}")]
    public async Task<IActionResult> Delete(int venueId)
    {
        int result = await _venueService.DeleteVenueAsync(venueId);

        if (result <= 0)
            return NotFound($"Venue with ID {venueId} not found.");

        return NoContent();
    }
}
