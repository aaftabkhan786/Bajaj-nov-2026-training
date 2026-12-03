using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
using PO.Models;
using PO.Repository;
namespace PO.Repositories;

public static class InfrastructureExtentions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        services.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        services.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
        services.AddScoped<ICommonRepository<Invoice>, CommonRepository<Invoice>>();
        services.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        services.AddScoped<ICommonRepository<OrderDetail>, CommonRepository<OrderDetail>>();
        services.AddScoped<ICommonRepository<Payment>, CommonRepository<Payment>>();
        services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        services.AddScoped<ICommonRepository<Shipper>, CommonRepository<Shipper>>();
        services.AddScoped<ICommonRepository<Supplier>, CommonRepository<Supplier>>();
        return services;
    }
}



