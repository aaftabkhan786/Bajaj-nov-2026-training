
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class CustomerServices
{
    private readonly ICommonRepository<Customer> _customerRepository;

    public CustomerServices(
        ICommonRepository<Customer> customerRepository)
    {
        _customerRepository = customerRepository;
    }

    // GET ALL CUSTOMERS
    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    // GET CUSTOMER BY ID
    public async Task<Customer?> GetCustomerDetailsAsync(int customerId)
    {
        return await _customerRepository.GetDetailsAsync(customerId);
    }

    // REGISTER CUSTOMER
    public async Task<int> RegisterCustomerAsync(Customer customer)
    {
        await _customerRepository.InsertAsync(customer);

        return await _customerRepository.SaveChangesAsync();
    }

    // MODIFY CUSTOMER
    public async Task<int> ModifyCustomerAsync(Customer customer)
    {
        await _customerRepository.UpdateAsync(customer);

        return await _customerRepository.SaveChangesAsync();
    }

    // DELETE CUSTOMER
    public async Task<int> DeleteCustomerAsync(Customer customer)
    {
        await _customerRepository.DeleteAsync(customer);

        return await _customerRepository.SaveChangesAsync();
    }
}
