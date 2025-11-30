using Brookies.Data;
using Brookies.Models;
using Brookies.Models.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Brookies.Models.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges(); 
        }

        public Order GetOrderById(int orderId)
        {
            return _context.Orders
                .Include(o => o.CartItems) 
                .FirstOrDefault(o => o.OrderID == orderId);
        }
    }
}
