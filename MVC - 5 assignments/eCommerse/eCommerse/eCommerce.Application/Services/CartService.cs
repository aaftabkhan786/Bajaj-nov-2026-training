using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CartService
{

    private readonly ICommonRepository<Cart> _cartRepository;

    public CartService(ICommonRepository<Cart> cartRepository)
    {
        this._cartRepository = cartRepository;
    }

    //public async Task<List<Cart>> GetAllCategoriesAsync()
    //{
    //    return await cartRepository.GetAllAsync();
    //}

    public async Task<Cart> GetCartsDetailsAsync(int cartId)
    {
        return await _cartRepository.GetByIdAsync(cartId);
    }

    public async Task<int> CreateCartAsync(Cart cart)
    {
        return await _cartRepository.AddAsync(cart);
    }

    public async Task<int> DeleteCartAsync(int cartId)
    {
        return await _cartRepository.DeleteAsync(cartId);
    }
}
