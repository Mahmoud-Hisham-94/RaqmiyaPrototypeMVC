using Microsoft.EntityFrameworkCore;
using ITI_Raqmiya_MVC.Data;
using ITI_Raqmiya_MVC.Models;
using ITI_Raqmiya_MVC.Repository.Repository_Interface;

namespace ITI_Raqmiya_MVC.Repository.Repos_Implementation
{
    public class OrderRepository : IOrderRepository
    {
        private readonly RaqmiyaContext _context;

        public OrderRepository(RaqmiyaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.Product)
                .ThenInclude(p => p.Creator)
                .Where(o => o.BuyerId == userId)
                .OrderByDescending(o => o.OrderedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.Product)
                .ThenInclude(p => p.Creator)
                .Include(o => o.Buyer)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<IEnumerable<Order>> CreateOrdersAsync(IEnumerable<Order> orders)
        {
            _context.Orders.AddRange(orders);
            await _context.SaveChangesAsync();
            return orders;
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}
