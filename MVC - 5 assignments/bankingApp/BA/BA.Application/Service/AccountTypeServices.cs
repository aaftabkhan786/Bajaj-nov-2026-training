
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class AccountTypeServices
{
    private readonly ICommonRepository<AccountType> _accountTypeRepository;

    public AccountTypeServices(
        ICommonRepository<AccountType> accountTypeRepository)
    {
        _accountTypeRepository = accountTypeRepository;
    }

    public async Task<List<AccountType>> GetAllAccountTypesAsync()
        => await _accountTypeRepository.GetAllAsync();

    public async Task<AccountType?> GetAccountTypeDetailsAsync(int id)
        => await _accountTypeRepository.GetDetailsAsync(id);

    public async Task<int> RegisterAccountTypeAsync(AccountType accountType)
    {
        await _accountTypeRepository.InsertAsync(accountType);
        return await _accountTypeRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyAccountTypeAsync(AccountType accountType)
    {
        await _accountTypeRepository.UpdateAsync(accountType);
        return await _accountTypeRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteAccountTypeAsync(AccountType accountType)
    {
        await _accountTypeRepository.DeleteAsync(accountType);
        return await _accountTypeRepository.SaveChangesAsync();
    }
}
