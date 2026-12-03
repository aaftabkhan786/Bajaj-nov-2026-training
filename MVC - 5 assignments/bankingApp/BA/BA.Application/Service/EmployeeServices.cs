
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class EmployeeServices
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeeServices(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
        => await _employeeRepository.GetAllAsync();

    public async Task<Employee?> GetEmployeeDetailsAsync(int employeeId)
        => await _employeeRepository.GetDetailsAsync(employeeId);

    public async Task<int> RegisterEmployeeAsync(Employee employee)
    {
        await _employeeRepository.InsertAsync(employee);
        return await _employeeRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyEmployeeAsync(Employee employee)
    {
        await _employeeRepository.UpdateAsync(employee);
        return await _employeeRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteEmployeeAsync(Employee employee)
    {
        await _employeeRepository.DeleteAsync(employee);
        return await _employeeRepository.SaveChangesAsync();
    }
}
