using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CartItemService
{

    private readonly ICommonRepository<CartItem> cartItemRepository;

    public CartItemService(ICommonRepository<CartItem> cartItemRepository)
    {
        this.cartItemRepository = cartItemRepository;
    }

    public async Task<IEnumerable<CartItem>> GetCartItemsByCartId(int cartId)
    {
        // Implementation for fetching cart items by cart ID
        return (await cartItemRepository.GetAllAsync()).Where(ci => ci.CartId == cartId);
    }

    public async Task<int> AddNewCartItem(CartItem cartItem)
    {
        return await cartItemRepository.AddAsync(cartItem);
    }
    public async Task<int> UpdateCartItem(CartItem cartItem)
    {
        return await cartItemRepository.UpdateAsync(cartItem);
    }

    public async Task<int> RemoveCartItem(int cartItemId)
    {
        return await cartItemRepository.DeleteAsync(cartItemId);
    }
}
