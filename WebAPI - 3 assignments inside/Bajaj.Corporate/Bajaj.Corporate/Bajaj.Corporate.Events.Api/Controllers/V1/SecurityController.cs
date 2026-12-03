using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;
using Bajaj.Corporate.Events.Domain.VMs;
using Microsoft.Identity.Client;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class SecurityController(SecurityService _securityService) : ControllerBase
{
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPost]
    public async Task<ActionResult<AuthenticationResponse>> Post(User user)
    {
        var result = await _securityService.AuthenticateCredentials(user);
        if (result.IsAuthenticated)
        {
            return Ok(result);
        }
        else
        {
            return NotFound(result);
        }
    }

}
