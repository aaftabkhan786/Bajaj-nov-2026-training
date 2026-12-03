
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class OrganizationService
{
    private readonly ICommonRepository<Organization> _organizationRepository;

    public OrganizationService(
        ICommonRepository<Organization> organizationRepository)
    {
        _organizationRepository = organizationRepository;
    }

    public async Task<List<Organization>> GetAllOrganizationsAsync()
    {
        return await _organizationRepository.GetAllAsync();
    }

    public async Task<Organization?> GetOrganizationByIdAsync(int id)
    {
        return await _organizationRepository.GetByIdAsync(id);
    }

    public async Task<int> AddOrganizationAsync(Organization organization)
    {
        return await _organizationRepository.AddAsync(organization);
    }

    public async Task<int> UpdateOrganizationAsync(Organization organization)
    {
        return await _organizationRepository.UpdateAsync(organization);
    }

    public async Task<int> DeleteOrganizationAsync(int id)
    {
        return await _organizationRepository.DeleteAsync(id);
    }
}
