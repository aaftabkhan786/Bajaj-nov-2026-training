
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class RolesService
{
    private readonly ICommonRepository<Role> _rolesRepository;

    public RolesService(ICommonRepository<Role> rolesRepository)
    {
        _rolesRepository = rolesRepository;
    }

    // GET ALL
    public async Task<List<Role>> GetAllRolesAsync()
    {
        return await _rolesRepository.GetAllAsync();
    }

    // GET BY ID
    public async Task<Role?> GetRoleDetailsAsync(int roleId)
    {
        return await _rolesRepository.GetByIdAsync(roleId);
    }

    // POST
    public async Task<int> RegisterRole(Role role)
    {
        return await _rolesRepository.AddAsync(role);
    }

    // PUT
    public async Task<int> ModifyRole(Role role)
    {
        return await _rolesRepository.UpdateAsync(role);
    }

    // DELETE
    public async Task<int> DeleteRole(int roleId)
    {
        return await _rolesRepository.DeleteAsync(roleId);
    }
}
