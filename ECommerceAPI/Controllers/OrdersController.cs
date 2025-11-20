using ECommerceAPI.DTOs;
using ECommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _svc;
        public OrdersController(IOrderService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(OrderCreateDTO dto)
        {
            // get userId from token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var items = dto.Items.Select(i => (i.ProductId, i.Quantity)).ToList();
            var order = await _svc.PlaceOrder(userId, items);
            if (order == null) return BadRequest(new { message = "Order could not be placed (stock?)" });

            return Ok(order);
        }

        [HttpGet("myorders")]
        public async Task<IActionResult> MyOrders()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var orders = await _svc.GetUserOrders(userId);
            return Ok(orders);
        }
    }
}
