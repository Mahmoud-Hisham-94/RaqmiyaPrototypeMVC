using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ITI_Raqmiya_MVC.Repository.Repository_Interface;
using ITI_Raqmiya_MVC.ViewModels.Cart;
using ITI_Raqmiya_MVC.Models;

namespace ITI_Raqmiya_MVC.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ICartRepository _cartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(ICartRepository cartRepository, IOrderRepository orderRepository, ILogger<CheckoutController> logger)
        {
            _cartRepository = cartRepository;
            _orderRepository = orderRepository;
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

                if (cart == null || !cart.CartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty";
                    return RedirectToAction("Index", "Cart");
                }

                var viewModel = new CartViewModel();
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

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading checkout");
                TempData["ErrorMessage"] = "Error loading checkout";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessOrder()
        {
            try
            {
                var userId = GetCurrentUserId();
                var cart = await _cartRepository.GetUserCartAsync(userId);

                if (cart == null || !cart.CartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty";
                    return RedirectToAction("Index", "Cart");
                }

                // Create orders for each cart item
                var orders = new List<Order>();
                foreach (var cartItem in cart.CartItems)
                {
                    var order = new Order
                    {
                        BuyerId = userId,
                        ProductId = cartItem.ProductId,
                        PricePaid = cartItem.UnitPrice,
                        Currency = "USD", // You might want to get this from the product
                        TransactionId = Guid.NewGuid().ToString(),
                        PaymentStatus = "completed", // For demo purposes
                        OrderedAt = DateTime.UtcNow
                    };
                    orders.Add(order);
                }

                // Save orders
                await _orderRepository.CreateOrdersAsync(orders);

                // Clear the cart
                await _cartRepository.ClearCartAsync(userId);

                TempData["SuccessMessage"] = "Order placed successfully! Thank you for your purchase.";
                return RedirectToAction("Success");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing order");
                TempData["ErrorMessage"] = "Error processing order. Please try again.";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }

        [HttpPost("BuyNow/{productId}")]
        public async Task<IActionResult> BuyNow(int productId)
        {
            try
            {
                var userId = GetCurrentUserId();
                
                // Add product to cart with quantity 1
                await _cartRepository.AddToCartAsync(userId, productId, 1);
                
                // Redirect to checkout
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product to cart for direct purchase");
                TempData["ErrorMessage"] = "Error adding product to cart";
                return RedirectToAction("Details", "Products", new { id = productId });
            }
        }
    }
}
