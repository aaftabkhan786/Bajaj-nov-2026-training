
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class TransactionTypeServices
{
    private readonly ICommonRepository<TransactionType> _transactionTypeRepository;

    public TransactionTypeServices(
        ICommonRepository<TransactionType> transactionTypeRepository)
    {
        _transactionTypeRepository = transactionTypeRepository;
    }

    public async Task<List<TransactionType>> GetAllTransactionTypesAsync()
        => await _transactionTypeRepository.GetAllAsync();

    public async Task<TransactionType?> GetTransactionTypeDetailsAsync(int id)
        => await _transactionTypeRepository.GetDetailsAsync(id);

    public async Task<int> RegisterTransactionTypeAsync(TransactionType transactionType)
    {
        await _transactionTypeRepository.InsertAsync(transactionType);
        return await _transactionTypeRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyTransactionTypeAsync(TransactionType transactionType)
    {
        await _transactionTypeRepository.UpdateAsync(transactionType);
        return await _transactionTypeRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteTransactionTypeAsync(TransactionType transactionType)
    {
        await _transactionTypeRepository.DeleteAsync(transactionType);
        return await _transactionTypeRepository.SaveChangesAsync();
    }
}
