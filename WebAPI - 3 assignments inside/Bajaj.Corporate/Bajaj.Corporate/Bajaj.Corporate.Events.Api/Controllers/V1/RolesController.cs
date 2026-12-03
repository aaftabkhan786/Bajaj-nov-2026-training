
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
//[EnableCors(policyName:"BajajPolicy")]
//[Authorize(Roles = "Administrator")]
public class RolesController : ControllerBase
{
    private readonly RolesService _rolesService;

    public RolesController(RolesService rolesService)
    {
        _rolesService = rolesService;
    }

    // GET: api/v1/Roles
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<Role>>> GetAllRoles()
    {
        var roles = await _rolesService.GetAllRolesAsync();

        return Ok(roles);
    }

    // GET: api/v1/Roles/1
    [MapToApiVersion("1.0")]
    [HttpGet("{roleId:int}")]
    public async Task<ActionResult<Role>> GetRoleById(int roleId)
    {
        var role = await _rolesService.GetRoleDetailsAsync(roleId);

        if (role == null)
            return NotFound($"Role with ID {roleId} not found.");

        return Ok(role);
    }

    // POST: api/v1/Roles
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<Role>> Post(Role role)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result = await _rolesService.RegisterRole(role);

        if (result <= 0)
            return BadRequest("Role registration failed.");

        return CreatedAtAction(
            nameof(GetRoleById),
            new
            {
                version = "1.0",
                roleId = role.RoleId
            },
            role
        );
    }

    // PUT: api/v1/Roles/1
    [MapToApiVersion("1.0")]
    [HttpPut("{roleId:int}")]
    public async Task<IActionResult> Put(int roleId, Role role)
    {
        var existingRole =
            await _rolesService.GetRoleDetailsAsync(roleId);

        if (existingRole == null)
            return NotFound($"Role with ID {roleId} not found.");

        existingRole.RoleName = role.RoleName;
        existingRole.Description = role.Description;

        int result = await _rolesService.ModifyRole(existingRole);

        if (result <= 0)
            return BadRequest("Role update failed.");

        return NoContent();
    }

    // DELETE: api/v1/Roles/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{roleId:int}")]
    public async Task<IActionResult> Delete(int roleId)
    {
        int result = await _rolesService.DeleteRole(roleId);

        if (result <= 0)
            return NotFound($"Role with ID {roleId} not found.");

        return NoContent();
    }
}
