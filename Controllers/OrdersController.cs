using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YenThanh.API.Data;
using YenThanh.API.Models;

namespace YenThanh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders([FromQuery] string? email)
        {
            var query = _context.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(o => o.CustomerEmail == email);
            }

            return await query
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            if (order.OrderItems == null || !order.OrderItems.Any())
            {
                return BadRequest("Order must contain at least one item.");
            }

            var productIds = order.OrderItems.Select(x => x.ProductId).ToList();
            var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
            var productDict = products.ToDictionary(p => p.Id);

            decimal total = 0;
            foreach (var item in order.OrderItems)
            {
                if (productDict.TryGetValue(item.ProductId, out var product))
                {
                    item.UnitPrice = product.Price;
                    total += item.UnitPrice * item.Quantity;
                }
                item.Product = null;
                item.Order = null;
            }
            order.TotalAmount = total;
            order.CreatedAt = DateTime.UtcNow;
            order.Status = "Pending";

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(order);
        }
        // PATCH: api/Orders/{id}/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound("Order not found");
            }

            var validStatuses = new[] { "Pending", "Preparing", "Shipping", "Completed", "Canceled" };
            if (!validStatuses.Contains(status))
            {
                return BadRequest("Invalid status");
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            return Ok(order);
        }
    }
}
