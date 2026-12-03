
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bajaj.Corporate.Events.Application;

public static class ServiceExtentions
{
    public static IServiceCollection AddServiceRegistrations(
        this IServiceCollection services)
    {
        // Existing services
        services.AddScoped<RolesService>();
        services.AddScoped<UsersService>();

        // Organization services
        services.AddScoped<OrganizationService>();
        services.AddScoped<DepartmentService>();
        services.AddScoped<EmployeeService>();

        // Event management services
        services.AddScoped<EventCategoryService>();
        services.AddScoped<VenueService>();
        services.AddScoped<EventService>();
        services.AddScoped<EventSessionService>();
        services.AddScoped<EventRegistrationService>();
        services.AddScoped<EventFeedbackService>();

        services.AddScoped<SecurityService>();
        services.AddScoped<ITokenGenerator,TokenGeneratorServices>();

        return services;
    }
}
