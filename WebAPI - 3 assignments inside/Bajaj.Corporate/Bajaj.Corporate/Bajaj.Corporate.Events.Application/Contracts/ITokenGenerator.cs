using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contracts;

public interface ITokenGenerator
{
    string GenerateToken(User user);
}
