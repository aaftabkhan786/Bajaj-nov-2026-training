
using BA.Application.Constraints;
using BA.Entities.Entities;

namespace BA.Application.Service;

public class CardServices
{
    private readonly ICommonRepository<Card> _cardRepository;

    public CardServices(ICommonRepository<Card> cardRepository)
    {
        _cardRepository = cardRepository;
    }

    public async Task<List<Card>> GetAllCardsAsync()
        => await _cardRepository.GetAllAsync();

    public async Task<Card?> GetCardDetailsAsync(int id)
        => await _cardRepository.GetDetailsAsync(id);

    public async Task<int> RegisterCardAsync(Card card)
    {
        await _cardRepository.InsertAsync(card);
        return await _cardRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyCardAsync(Card card)
    {
        await _cardRepository.UpdateAsync(card);
        return await _cardRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteCardAsync(Card card)
    {
        await _cardRepository.DeleteAsync(card);
        return await _cardRepository.SaveChangesAsync();
    }
}
