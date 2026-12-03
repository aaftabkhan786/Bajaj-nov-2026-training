using Microsoft.Extensions.DependencyInjection;
using PO.Application.Services;
using PO.Models;

namespace PO.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {

        services.AddScoped<CategoryService>();
        services.AddScoped<CustomerService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<InvoiceService>();
        services.AddScoped<OrderService>();
        services.AddScoped<OrderDetailService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<ProductService>();
        services.AddScoped<ShipperService>();
        services.AddScoped<SupplierService>();

        return services;
    }
}
