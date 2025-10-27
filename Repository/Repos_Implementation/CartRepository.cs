using Microsoft.EntityFrameworkCore;
using ITI_Raqmiya_MVC.Data;
using ITI_Raqmiya_MVC.Models;
using ITI_Raqmiya_MVC.Repository.Repository_Interface;

namespace ITI_Raqmiya_MVC.Repository.Repos_Implementation
{
    public class CartRepository : ICartRepository
    {
        private readonly RaqmiyaContext _context;

        public CartRepository(RaqmiyaContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetUserCartAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .ThenInclude(p => p.Creator)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart> GetOrCreateUserCartAsync(int userId)
        {
            var cart = await GetUserCartAsync(userId);
            
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<CartItem?> GetCartItemAsync(int cartId, int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == productId);
        }

        public async Task<CartItem> AddToCartAsync(int userId, int productId, int quantity = 1)
        {
            var cart = await GetOrCreateUserCartAsync(userId);
            var product = await _context.Products.FindAsync(productId);
            
            if (product == null)
                throw new ArgumentException("Product not found");

            var existingItem = await GetCartItemAsync(cart.Id, productId);
            
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = product.Price;
                _context.CartItems.Update(existingItem);
                await _context.SaveChangesAsync();
                return existingItem;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    AddedAt = DateTime.UtcNow
                };
                
                _context.CartItems.Add(cartItem);
                cart.UpdatedAt = DateTime.UtcNow;
                _context.Carts.Update(cart);
                await _context.SaveChangesAsync();
                return cartItem;
            }
        }

        public async Task<CartItem> UpdateCartItemQuantityAsync(int cartItemId, int quantity)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
                throw new ArgumentException("Cart item not found");

            cartItem.Quantity = quantity;
            _context.CartItems.Update(cartItem);
            
            // Update cart timestamp
            var cart = await _context.Carts.FindAsync(cartItem.CartId);
            if (cart != null)
            {
                cart.UpdatedAt = DateTime.UtcNow;
                _context.Carts.Update(cart);
            }
            
            await _context.SaveChangesAsync();
            return cartItem;
        }

        public async Task RemoveFromCartAsync(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
                return;

            _context.CartItems.Remove(cartItem);
            
            // Update cart timestamp
            var cart = await _context.Carts.FindAsync(cartItem.CartId);
            if (cart != null)
            {
                cart.UpdatedAt = DateTime.UtcNow;
                _context.Carts.Update(cart);
            }
            
            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await GetUserCartAsync(userId);
            if (cart == null)
                return;

            _context.CartItems.RemoveRange(cart.CartItems);
            cart.UpdatedAt = DateTime.UtcNow;
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsProductInCartAsync(int userId, int productId)
        {
            var cart = await GetUserCartAsync(userId);
            if (cart == null)
                return false;

            return cart.CartItems.Any(ci => ci.ProductId == productId);
        }

        public async Task<int> GetCartItemCountAsync(int userId)
        {
            var cart = await GetUserCartAsync(userId);
            if (cart == null)
                return 0;

            return cart.CartItems.Sum(ci => ci.Quantity);
        }
    }
}
