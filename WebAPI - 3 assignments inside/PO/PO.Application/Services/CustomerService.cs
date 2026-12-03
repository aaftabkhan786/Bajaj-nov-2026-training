using PO.Models;
using PO.Application.Contracts;

namespace PO.Application.Services;

public class CustomerService
{
    private readonly ICommonRepository<Customer> _customerRepository;

    public CustomerService(ICommonRepository<Customer> customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<List<Customer>> GetAllCustomerAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<Customer> GetCustomerDetailsAsync(int CustomerId)
    {
        return await _customerRepository.GetByIdAsync(CustomerId);
    }

    public async Task<int> RegisterCustomer(Customer item)
    {
        return await _customerRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyCustomer(Customer item)
    {
         return await _customerRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteCustomer(int id)
    {
        return await _customerRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Customer>> GetPagedCustomersAsync(
    PaginationParams parameters)
    {
        return await _customerRepository.GetPagedAsync(parameters);
    }
}
