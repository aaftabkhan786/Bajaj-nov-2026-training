using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
using PO.Entities;

namespace PO.Repository;

public static class RepositoryExtentions
{
    public static IServiceCollection AddRepositoryRegistration(this IServiceCollection collection)
    {
        collection.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        collection.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        collection.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        collection.AddScoped<ICommonRepository<Invoice>, CommonRepository<Invoice>>();

        return collection;
    }
}
