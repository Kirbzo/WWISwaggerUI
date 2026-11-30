using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesTrackerController : ControllerBase
    {

        private readonly WwiDbContext _context;
        public record CustomerSummeryDTO(string Name, string Company, int TotalOrders, decimal TotalSpent);

        public SalesTrackerController(WwiDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers([FromQuery] decimal? minSpent, [FromQuery] int? minOrders)
        {
            var query = _context.Customers
                .AsNoTracking()
                .Select(c => new { 
                    Name = c.PrimaryContactPerson.FullName,
                    Company = c.CustomerName,
                    TotalOrders = c.Orders.Count,
                    TotalSpent = c.Orders
                        .SelectMany(o => o.OrderLines)
                        .Sum(ol => (decimal?)(ol.Quantity * ol.UnitPrice)) ?? 0m
                });

            if (minSpent.HasValue)
                query = query.Where(c => c.TotalSpent >= minSpent.Value);

            if (minOrders.HasValue)
                query = query.Where(c => c.TotalOrders >= minOrders.Value);

            var results = await query
                .OrderByDescending(c => c.TotalSpent)
                .Select(c => new CustomerSummeryDTO(c.Name, c.Company, c.TotalOrders, c.TotalSpent))
                .ToListAsync();

            if (!results.Any())
            {
                return Ok(new
                {
                    message = "No customers meet the chosen filter criteria.",
                    count = 0,
                    customers = results
                });
            }

            return Ok(new
            {
                message = "Success",
                count = results.Count,
                customers = results
            });

        }
    }
}
