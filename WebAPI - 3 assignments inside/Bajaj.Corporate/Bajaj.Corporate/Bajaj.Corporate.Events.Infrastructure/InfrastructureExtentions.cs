
using Bajaj.Corporate.Events.Application;
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Bajaj.Corporate.Events.Infrastructure;

public static class InfrastructureExtentions
{
    public static IServiceCollection AddInfrastructureRegistrations(
        this IServiceCollection services)
    {
        // Existing registrations
        services.AddScoped<ICommonRepository<Role>, CommonRepository<Role>>();
        services.AddScoped<ICommonRepository<User>, CommonRepository<User>>();

        // Organization registrations
        services.AddScoped<ICommonRepository<Organization>, CommonRepository<Organization>>();
        services.AddScoped<ICommonRepository<Department>, CommonRepository<Department>>();
        services.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();

        // Event management registrations
        services.AddScoped<ICommonRepository<EventCategory>, CommonRepository<EventCategory>>();
        services.AddScoped<ICommonRepository<Venue>, CommonRepository<Venue>>();
        services.AddScoped<ICommonRepository<Event>, CommonRepository<Event>>();
        services.AddScoped<ICommonRepository<EventSession>, CommonRepository<EventSession>>();
        services.AddScoped<ICommonRepository<EventRegistration>, CommonRepository<EventRegistration>>();
        services.AddScoped<ICommonRepository<EventFeedback>, CommonRepository<EventFeedback>>();


        services.AddScoped<ISecurityRepository, SecurityRepository>();

        return services;
    }
}
