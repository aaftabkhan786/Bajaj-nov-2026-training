
using BA.Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace BA.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(
        this IServiceCollection services)
    {
        services.AddScoped<CustomerServices>();
        services.AddScoped<EmployeeServices>();
        services.AddScoped<BranchServices>();
        services.AddScoped<AccountServices>();
        services.AddScoped<AccountTypeServices>();
        services.AddScoped<TransactionServices>();
        services.AddScoped<TransactionTypeServices>();
        services.AddScoped<BeneficiaryServices>();
        services.AddScoped<LoanServices>();
        services.AddScoped<LoanPaymentServices>();
        services.AddScoped<CardServices>();
        services.AddScoped<NomineeServices>();

        return services;
    }
}
