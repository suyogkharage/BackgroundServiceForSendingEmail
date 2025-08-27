using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersBGService.Data;
using OrdersBGService.Models;
using System.Data.Entity;

namespace OrdersBGService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(AppDbContext db, ILogger<OrdersController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<PlaceOrderResponseDto>> PlaceOrder([FromBody] PlaceOrderRequestDto request, CancellationToken ct)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest("At least one order item is required.");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            try
            {
                var order = new Orders
                {
                    CustomerEmail = request.CustomerEmail,
                    CreatedAt = DateTime.UtcNow
                };

                foreach (var i in request.Items)
                {
                    if (i.Quantity <= 0 || i.UnitPrice < 0)
                        return BadRequest("Invalid quantity or unit price.");

                    order.Items.Add(new OrderItem
                    {
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    });
                }

                order.TotalAmount = order.Items.Sum(x => x.Quantity * x.UnitPrice);

                _db.Orders.Add(order);
                await _db.SaveChangesAsync(); // Order + Items get Ids

                // Insert EmailQueue ONLY after order persisted successfully
                var subject = $"Order #{order.Id} confirmation";
                var body = $@"<h3>Thanks for your order</h3>
                          <p>Order Id: {order.Id}</p>
                          <p>Total: {order.TotalAmount:C}</p>";
                _db.EmailQueue.Add(new EmailQueue
                {
                    ToEmail = order.CustomerEmail,
                    Subject = subject,
                    Body = body
                });

                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id },
                    new PlaceOrderResponseDto { OrderId = order.Id, TotalAmount = order.TotalAmount, Message = "Order placed." });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                _logger.LogError(ex, "Failed to place order.");
                return StatusCode(500, "Failed to place order.");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Orders>> GetOrder(int id, CancellationToken ct)
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

            return order is null ? NotFound() : Ok(order);
        }
    }
}
