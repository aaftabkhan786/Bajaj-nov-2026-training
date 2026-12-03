using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application;

public interface ISecurityRepository
{

    Task<User>? AuthenticateCredentials(string userName);
}
