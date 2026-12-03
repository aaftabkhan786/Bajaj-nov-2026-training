
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class DepartmentService
{
    private readonly ICommonRepository<Department> _departmentRepository;

    public DepartmentService(
        ICommonRepository<Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<List<Department>> GetAllDepartmentsAsync()
    {
        return await _departmentRepository.GetAllAsync();
    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        return await _departmentRepository.GetByIdAsync(id);
    }

    public async Task<int> AddDepartmentAsync(Department department)
    {
        return await _departmentRepository.AddAsync(department);
    }

    public async Task<int> UpdateDepartmentAsync(Department department)
    {
        return await _departmentRepository.UpdateAsync(department);
    }

    public async Task<int> DeleteDepartmentAsync(int id)
    {
        return await _departmentRepository.DeleteAsync(id);
    }
}
