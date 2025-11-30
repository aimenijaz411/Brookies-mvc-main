using Brookies.Models;

namespace Brookies.Models.Interfaces
{
    public interface IOrderRepository
    {
        void AddOrder(Order order);
        Order GetOrderById(int orderId);
    }
}
