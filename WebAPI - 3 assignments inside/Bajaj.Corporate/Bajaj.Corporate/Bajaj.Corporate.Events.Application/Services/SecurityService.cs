using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Corporate.Events.Domain.VMs;
using Microsoft.IdentityModel.Protocols;

namespace Bajaj.Corporate.Events.Application.Services;

public class SecurityService(ISecurityRepository _securityRepository, ITokenGenerator _tokenGenerator)
{
    public async Task<AuthenticationResponse> AuthenticateCredentials(User user)
    {
        AuthenticationResponse authorized = new AuthenticationResponse();
        var existingUser = await _securityRepository.AuthenticateCredentials(user.UserName);

        if (existingUser != null)
        {
            authorized.IsAuthenticated = BCrypt.Net.BCrypt.Verify(user.Password, existingUser.Password);
            if (authorized.IsAuthenticated)
            {
                authorized.Role = existingUser.Role.RoleName;
                authorized.UserName = existingUser.UserName;
                authorized.AuthToken = _tokenGenerator.GenerateToken(existingUser);
                authorized.Message = "You Have Logged In successfully!";
                return authorized;
            }
            authorized.Message = "Please Check your credential! Login Failed!";
            return authorized;
        }
        authorized.Message = "User Not Exist";
        return authorized;

    }
}
