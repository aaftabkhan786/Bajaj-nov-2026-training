
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class LoanServices
{
    private readonly ICommonRepository<Loan> _loanRepository;

    public LoanServices(ICommonRepository<Loan> loanRepository)
    {
        _loanRepository = loanRepository;
    }

    public async Task<List<Loan>> GetAllLoansAsync()
        => await _loanRepository.GetAllAsync();

    public async Task<Loan?> GetLoanDetailsAsync(int id)
        => await _loanRepository.GetDetailsAsync(id);

    public async Task<int> RegisterLoanAsync(Loan loan)
    {
        await _loanRepository.InsertAsync(loan);
        return await _loanRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyLoanAsync(Loan loan)
    {
        await _loanRepository.UpdateAsync(loan);
        return await _loanRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteLoanAsync(Loan loan)
    {
        await _loanRepository.DeleteAsync(loan);
        return await _loanRepository.SaveChangesAsync();
    }
}
