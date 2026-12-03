namespace Bajaj.Corporate.Events.Domain.VMs;

public class AuthenticationResponse
{
    public bool IsAuthenticated { get; set; } = false;

    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
