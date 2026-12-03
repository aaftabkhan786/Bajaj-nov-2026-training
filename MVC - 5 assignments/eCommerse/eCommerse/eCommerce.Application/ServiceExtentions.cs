using eCommerce.Application.Services;
using eCommerce.Domain.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Application;

public static class ServiceExtentions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {

        services.AddScoped<ProductService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<CartService>();
        services.AddScoped<CartItemService>();
        services.AddScoped<CommonQueriesService>();
        
        return services;
    }
}
