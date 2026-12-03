using Microsoft.Extensions.DependencyInjection;
using PO.Application.Services;

namespace PO.Application;

public static class ServiceExtentions
{

    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<CustomerService>();
        collection.AddScoped<CategoryService>();

        return collection;
    }
    
}
