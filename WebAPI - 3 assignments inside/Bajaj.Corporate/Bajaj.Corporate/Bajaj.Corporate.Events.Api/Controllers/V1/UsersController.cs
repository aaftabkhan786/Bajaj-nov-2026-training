
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class UsersController : ControllerBase
{
    private readonly UsersService _usersService;

    public UsersController(UsersService usersService)
    {
        _usersService = usersService;
    }

    // GET: api/v1/Users
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAllUsers()
    {
        var users = await _usersService.GetAllUsersAsync();

        return Ok(users);
    }

    // GET: api/v1/Users/1
    [MapToApiVersion("1.0")]
    [HttpGet("{userId:int}")]
    public async Task<ActionResult<User>> GetUserById(int userId)
    {
        var user = await _usersService.GetUserDetailsAsync(userId);

        if (user == null)
            return NotFound($"User with ID {userId} not found.");

        return Ok(user);
    }

    // POST: api/v1/Users
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<User>> Post(User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result = await _usersService.RegisterUser(user);

        if (result <= 0)
            return BadRequest("User registration failed. Check RoleId.");

        return CreatedAtAction(
            nameof(GetUserById),
            new
            {
                version = "1.0",
                userId = user.UserId
            },
            user
        );
    }

    // PUT: api/v1/Users/1
    [MapToApiVersion("1.0")]
    [HttpPut("{userId:int}")]
    public async Task<IActionResult> Put(int userId, User user)
    {
        var existingUser =
            await _usersService.GetUserDetailsAsync(userId);

        if (existingUser == null)
            return NotFound($"User with ID {userId} not found.");

        user.UserId = userId;

        int result = await _usersService.ModifyUser(user);

        if (result <= 0)
            return BadRequest("User update failed. Check RoleId.");

        return NoContent();
    }

    // DELETE: api/v1/Users/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{userId:int}")]
    public async Task<IActionResult> Delete(int userId)
    {
        int result = await _usersService.DeleteUser(userId);

        if (result <= 0)
            return NotFound($"User with ID {userId} not found.");

        return NoContent();
    }
}
