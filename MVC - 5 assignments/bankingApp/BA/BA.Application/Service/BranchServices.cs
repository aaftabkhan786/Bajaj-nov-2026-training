
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class BranchServices
{
    private readonly ICommonRepository<Branch> _branchRepository;

    public BranchServices(ICommonRepository<Branch> branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<List<Branch>> GetAllBranchesAsync()
        => await _branchRepository.GetAllAsync();

    public async Task<Branch?> GetBranchDetailsAsync(int branchId)
        => await _branchRepository.GetDetailsAsync(branchId);

    public async Task<int> RegisterBranchAsync(Branch branch)
    {
        await _branchRepository.InsertAsync(branch);
        return await _branchRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyBranchAsync(Branch branch)
    {
        await _branchRepository.UpdateAsync(branch);
        return await _branchRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteBranchAsync(Branch branch)
    {
        await _branchRepository.DeleteAsync(branch);
        return await _branchRepository.SaveChangesAsync();
    }
}
