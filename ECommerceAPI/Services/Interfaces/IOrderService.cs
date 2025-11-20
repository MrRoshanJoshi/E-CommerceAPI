using ECommerceAPI.Models;

namespace ECommerceAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> PlaceOrder(int userId, List<(int ProductId, int Quantity)> items);
        Task<IEnumerable<Order>> GetUserOrders(int userId);
    }
}
