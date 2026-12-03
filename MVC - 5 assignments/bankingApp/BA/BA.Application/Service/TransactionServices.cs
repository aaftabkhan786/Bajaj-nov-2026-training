
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class TransactionServices
{
    private readonly ICommonRepository<Transaction> _transactionRepository;

    public TransactionServices(
        ICommonRepository<Transaction> transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<List<Transaction>> GetAllTransactionsAsync()
        => await _transactionRepository.GetAllAsync();

    public async Task<Transaction?> GetTransactionDetailsAsync(int id)
        => await _transactionRepository.GetDetailsAsync(id);

    public async Task<int> RegisterTransactionAsync(Transaction transaction)
    {
        await _transactionRepository.InsertAsync(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyTransactionAsync(Transaction transaction)
    {
        await _transactionRepository.UpdateAsync(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteTransactionAsync(Transaction transaction)
    {
        await _transactionRepository.DeleteAsync(transaction);
        return await _transactionRepository.SaveChangesAsync();
    }
}
