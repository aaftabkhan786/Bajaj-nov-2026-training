
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class BeneficiaryServices
{
    private readonly ICommonRepository<Beneficiary> _beneficiaryRepository;

    public BeneficiaryServices(
        ICommonRepository<Beneficiary> beneficiaryRepository)
    {
        _beneficiaryRepository = beneficiaryRepository;
    }

    public async Task<List<Beneficiary>> GetAllBeneficiariesAsync()
        => await _beneficiaryRepository.GetAllAsync();

    public async Task<Beneficiary?> GetBeneficiaryDetailsAsync(int id)
        => await _beneficiaryRepository.GetDetailsAsync(id);

    public async Task<int> RegisterBeneficiaryAsync(Beneficiary beneficiary)
    {
        await _beneficiaryRepository.InsertAsync(beneficiary);
        return await _beneficiaryRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyBeneficiaryAsync(Beneficiary beneficiary)
    {
        await _beneficiaryRepository.UpdateAsync(beneficiary);
        return await _beneficiaryRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteBeneficiaryAsync(Beneficiary beneficiary)
    {
        await _beneficiaryRepository.DeleteAsync(beneficiary);
        return await _beneficiaryRepository.SaveChangesAsync();
    }
}

