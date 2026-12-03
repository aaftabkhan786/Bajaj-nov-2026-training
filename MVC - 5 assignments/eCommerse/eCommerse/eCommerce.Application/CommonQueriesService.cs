using eCommerce.Application.Contracts;

using eCommerce.Domain.ViewModels;


namespace eCommerce.Application;

public class CommonQueriesService(ICommonQueriesRepository commonQueriesRepository)
{
    public async Task<List<YourCartVm>> GetAllCartItemsAsync(int cartId)
    {
        return await commonQueriesRepository.GetAllCartItemsAsync(cartId);
    }
}
