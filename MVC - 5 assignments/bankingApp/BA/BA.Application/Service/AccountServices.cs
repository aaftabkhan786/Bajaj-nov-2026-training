
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class AccountServices
{
    private readonly ICommonRepository<Account> _accountRepository;

    public AccountServices(ICommonRepository<Account> accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<List<Account>> GetAllAccountsAsync()
        => await _accountRepository.GetAllAsync();

    public async Task<Account?> GetAccountDetailsAsync(int accountId)
        => await _accountRepository.GetDetailsAsync(accountId);

    public async Task<int> RegisterAccountAsync(Account account)
    {
        await _accountRepository.InsertAsync(account);
        return await _accountRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyAccountAsync(Account account)
    {
        await _accountRepository.UpdateAsync(account);
        return await _accountRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteAccountAsync(Account account)
    {
        await _accountRepository.DeleteAsync(account);
        return await _accountRepository.SaveChangesAsync();
    }
}
