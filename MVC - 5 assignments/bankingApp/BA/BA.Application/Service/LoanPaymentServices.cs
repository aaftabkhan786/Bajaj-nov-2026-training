
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class LoanPaymentServices
{
    private readonly ICommonRepository<LoanPayment> _loanPaymentRepository;

    public LoanPaymentServices(
        ICommonRepository<LoanPayment> loanPaymentRepository)
    {
        _loanPaymentRepository = loanPaymentRepository;
    }

    public async Task<List<LoanPayment>> GetAllLoanPaymentsAsync()
        => await _loanPaymentRepository.GetAllAsync();

    public async Task<LoanPayment?> GetLoanPaymentDetailsAsync(int id)
        => await _loanPaymentRepository.GetDetailsAsync(id);

    public async Task<int> RegisterLoanPaymentAsync(LoanPayment loanPayment)
    {
        await _loanPaymentRepository.InsertAsync(loanPayment);
        return await _loanPaymentRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyLoanPaymentAsync(LoanPayment loanPayment)
    {
        await _loanPaymentRepository.UpdateAsync(loanPayment);
        return await _loanPaymentRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteLoanPaymentAsync(LoanPayment loanPayment)
    {
        await _loanPaymentRepository.DeleteAsync(loanPayment);
        return await _loanPaymentRepository.SaveChangesAsync();
    }
}
