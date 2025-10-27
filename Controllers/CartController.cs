using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ITI_Raqmiya_MVC.Repository.Repository_Interface;
using ITI_Raqmiya_MVC.ViewModels.Cart;

namespace ITI_Raqmiya_MVC.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartRepository _cartRepository;
        private readonly ILogger<CartController> _logger;

        public CartController(ICartRepository cartRepository, ILogger<CartController> logger)
        {
            _cartRepository = cartRepository;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("User not authenticated");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = GetCurrentUserId();
                var cart = await _cartRepository.GetUserCartAsync(userId);

                var viewModel = new CartViewModel();
                
                if (cart != null && cart.CartItems.Any())
                {
                    viewModel.Items = cart.CartItems.Select(ci => new CartItemViewModel
                    {
                        Id = ci.Id,
                        ProductId = ci.ProductId,
                        ProductName = ci.Product.Name,
                        ProductImageUrl = ci.Product.CoverImageUrl ?? "",
                        UnitPrice = ci.UnitPrice,
                        Quantity = ci.Quantity,
                        TotalPrice = ci.UnitPrice * ci.Quantity,
                        CreatorUsername = ci.Product.Creator?.Username ?? "Unknown"
                    }).ToList();

                    viewModel.Subtotal = viewModel.Items.Sum(i => i.TotalPrice);
                    viewModel.Tax = viewModel.Subtotal * 0.1m; // 10% tax
                    viewModel.Total = viewModel.Subtotal + viewModel.Tax;
                    viewModel.TotalItems = viewModel.Items.Sum(i => i.Quantity);
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading cart");
                TempData["ErrorMessage"] = "Error loading cart";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartViewModel model)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _cartRepository.AddToCartAsync(userId, model.ProductId, model.Quantity);
                
                var cartItemCount = await _cartRepository.GetCartItemCountAsync(userId);
                
                return Json(new { 
                    success = true, 
                    message = "Product added to cart",
                    cartItemCount = cartItemCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product to cart");
                return Json(new { 
                    success = false, 
                    message = "Error adding product to cart" 
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateCartItemViewModel model)
        {
            try
            {
                if (model.Quantity <= 0)
                {
                    await _cartRepository.RemoveFromCartAsync(model.CartItemId);
                }
                else
                {
                    await _cartRepository.UpdateCartItemQuantityAsync(model.CartItemId, model.Quantity);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart item quantity");
                return Json(new { success = false, message = "Error updating quantity" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            try
            {
                await _cartRepository.RemoveFromCartAsync(cartItemId);
                TempData["SuccessMessage"] = "Item removed from cart";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing item from cart");
                TempData["ErrorMessage"] = "Error removing item from cart";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = GetCurrentUserId();
                await _cartRepository.ClearCartAsync(userId);
                TempData["SuccessMessage"] = "Cart cleared";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart");
                TempData["ErrorMessage"] = "Error clearing cart";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            try
            {
                var userId = GetCurrentUserId();
                var count = await _cartRepository.GetCartItemCountAsync(userId);
                return Json(new { count });
            }
            catch
            {
                return Json(new { count = 0 });
            }
        }
    }
}
