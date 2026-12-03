
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class OrganizationController : ControllerBase
{
    private readonly OrganizationService _organizationService;

    public OrganizationController(OrganizationService organizationService)
    {
        _organizationService = organizationService;
    }

    // GET: api/v1/Organization
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<Organization>>> GetAllOrganizations()
    {
        var organizations =
            await _organizationService.GetAllOrganizationsAsync();

        return Ok(organizations);
    }

    // GET: api/v1/Organization/1
    [MapToApiVersion("1.0")]
    [HttpGet("{organizationId:int}")]
    public async Task<ActionResult<Organization>> GetOrganizationById(
        int organizationId)
    {
        var organization =
            await _organizationService.GetOrganizationByIdAsync(organizationId);

        if (organization == null)
            return NotFound($"Organization with ID {organizationId} not found.");

        return Ok(organization);
    }

    // POST: api/v1/Organization
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<Organization>> Post(Organization organization)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result =
            await _organizationService.AddOrganizationAsync(organization);

        if (result <= 0)
            return BadRequest("Organization creation failed.");

        return CreatedAtAction(
            nameof(GetOrganizationById),
            new
            {
                version = "1.0",
                organizationId = organization.OrganizationId
            },
            organization
        );
    }

    // PUT: api/v1/Organization/1
    [MapToApiVersion("1.0")]
    [HttpPut("{organizationId:int}")]
    public async Task<IActionResult> Put(
        int organizationId,
        Organization organization)
    {
        var existingOrganization =
            await _organizationService.GetOrganizationByIdAsync(organizationId);

        if (existingOrganization == null)
            return NotFound($"Organization with ID {organizationId} not found.");

        existingOrganization.Name = organization.Name;
        existingOrganization.Domain = organization.Domain;
        existingOrganization.LogoUrl = organization.LogoUrl;

        int result =
            await _organizationService.UpdateOrganizationAsync(existingOrganization);

        if (result <= 0)
            return BadRequest("Organization update failed.");

        return NoContent();
    }

    // DELETE: api/v1/Organization/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{organizationId:int}")]
    public async Task<IActionResult> Delete(int organizationId)
    {
        int result =
            await _organizationService.DeleteOrganizationAsync(organizationId);

        if (result <= 0)
            return NotFound($"Organization with ID {organizationId} not found.");

        return NoContent();
    }
}
