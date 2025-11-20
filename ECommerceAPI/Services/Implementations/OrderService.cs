using ECommerceAPI.Data;
using ECommerceAPI.Models;
using ECommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace ECommerceAPI.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _db;
        public OrderService(ApplicationDbContext db) => _db = db;

        public async Task<Order?> PlaceOrder(int userId, List<(int ProductId, int Quantity)> items)
        {
            var order = new Order
            {
                UserId = userId,
                TotalAmount = 0m,
                OrderItems = new List<OrderItem>()
            };

            foreach (var it in items)
            {
                var product = await _db.Products.FindAsync(it.ProductId);
                if (product == null || product.Stock < it.Quantity) continue;

                order.TotalAmount += product.Price * it.Quantity;
                order.OrderItems.Add(new OrderItem { ProductId = product.Id, Quantity = it.Quantity });
                product.Stock -= it.Quantity;
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public async Task<IEnumerable<Order>> GetUserOrders(int userId) =>
            await _db.Orders
                     .Where(o => o.UserId == userId)
                     .Include(o => o.OrderItems)
                     .ThenInclude(i => i.Product)
                     .ToListAsync();
    }
}
