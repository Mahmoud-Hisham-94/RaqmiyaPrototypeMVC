using ITI_Raqmiya_MVC.Models;

namespace ITI_Raqmiya_MVC.Repository.Repository_Interface
{
    public interface ICartRepository
    {
        Task<Cart?> GetUserCartAsync(int userId);
        Task<Cart> GetOrCreateUserCartAsync(int userId);
        Task<CartItem?> GetCartItemAsync(int cartId, int productId);
        Task<CartItem> AddToCartAsync(int userId, int productId, int quantity = 1);
        Task<CartItem> UpdateCartItemQuantityAsync(int cartItemId, int quantity);
        Task RemoveFromCartAsync(int cartItemId);
        Task ClearCartAsync(int userId);
        Task<bool> IsProductInCartAsync(int userId, int productId);
        Task<int> GetCartItemCountAsync(int userId);
    }
}
