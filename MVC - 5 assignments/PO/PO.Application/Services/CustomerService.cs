using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class CustomerService
{
    private readonly ICommonRepository<Customer> _customerRepository;

    public CustomerService(ICommonRepository<Customer> customerRepository)
    {
        _customerRepository = customerRepository;
    }


    public async Task<List<Customer>> GetAllCustomers()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<Customer> GetCustomerDetails(int customerId)
    {
        return await _customerRepository.GetDetailsAsync(customerId);
    }

    public async Task<int> RegisterCustomer(Customer item)
    {
        await _customerRepository.InsertAsync(item);
        return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyCustomer(Customer item)
    {
        await _customerRepository.UpdateAsync(item);
        return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteCustomer(Customer item)
    {
        await _customerRepository.DeleteAsync(item);
        return await _customerRepository.SaveChangesAsync();
    }

    //public Task<int> SaveChangesAsync()
    //{

    //}
}
