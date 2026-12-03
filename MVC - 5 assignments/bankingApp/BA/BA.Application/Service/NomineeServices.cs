
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class NomineeServices
{
    private readonly ICommonRepository<Nominee> _nomineeRepository;

    public NomineeServices(ICommonRepository<Nominee> nomineeRepository)
    {
        _nomineeRepository = nomineeRepository;
    }

    public async Task<List<Nominee>> GetAllNomineesAsync()
        => await _nomineeRepository.GetAllAsync();

    public async Task<Nominee?> GetNomineeDetailsAsync(int id)
        => await _nomineeRepository.GetDetailsAsync(id);

    public async Task<int> RegisterNomineeAsync(Nominee nominee)
    {
        await _nomineeRepository.InsertAsync(nominee);
        return await _nomineeRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyNomineeAsync(Nominee nominee)
    {
        await _nomineeRepository.UpdateAsync(nominee);
        return await _nomineeRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteNomineeAsync(Nominee nominee)
    {
        await _nomineeRepository.DeleteAsync(nominee);
        return await _nomineeRepository.SaveChangesAsync();
    }
}
