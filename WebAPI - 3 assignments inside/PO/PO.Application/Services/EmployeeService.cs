using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class EmployeeService
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeeService(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<Employee>> GetAllEmployeeAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee> GetEmployeeDetailsAsync(int EmployeeId)
    {
        return await _employeeRepository.GetByIdAsync(EmployeeId);
    }

    public async Task<int> RegisterEmployee(Employee item)
    {
        return await _employeeRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyEmployee(Employee item)
    {
        return await _employeeRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteEmployee(int id)
    {
        return await _employeeRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Employee>> GetPagedEmployeeAsync(
    PaginationParams parameters)
    {
        return await _employeeRepository.GetPagedAsync(parameters);
    }
}
