
using BA.Application.Constraints;
using BA.Entities.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace BA.Repository;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositoryRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        collection.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
        collection.AddScoped<ICommonRepository<Branch>, CommonRepository<Branch>>();
        collection.AddScoped<ICommonRepository<Account>, CommonRepository<Account>>();
        collection.AddScoped<ICommonRepository<AccountType>, CommonRepository<AccountType>>();
        collection.AddScoped<ICommonRepository<Transaction>, CommonRepository<Transaction>>();
        collection.AddScoped<ICommonRepository<TransactionType>, CommonRepository<TransactionType>>();
        collection.AddScoped<ICommonRepository<Beneficiary>, CommonRepository<Beneficiary>>();
        collection.AddScoped<ICommonRepository<Loan>, CommonRepository<Loan>>();
        collection.AddScoped<ICommonRepository<LoanPayment>, CommonRepository<LoanPayment>>();
        collection.AddScoped<ICommonRepository<Card>, CommonRepository<Card>>();
        collection.AddScoped<ICommonRepository<Nominee>, CommonRepository<Nominee>>();

        return collection;
    }
}
