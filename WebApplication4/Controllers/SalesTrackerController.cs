using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesTrackerController : ControllerBase
    {
        public record Customer(string Name, string Company, int TotalOrders, decimal TotalSpent);

        private static readonly List<Customer> AllCustomers = new()
        {
            new("name1", "Wide World Importers",1000,1240.50m),
            new("name2","Tailspin Toys Wholesale", 2000, 1512.00m),
            new("name3","Northwind Traders", 3000, 675.30m),
            new("name4","Coho Winery", 4000, 2450.00m),
            new("name5","Adventure Works Retail", 5000, 1395.90m)
        };

        [HttpGet]
        public IActionResult GetCustomers([FromQuery] decimal? minSpent, [FromQuery] int? minOrders)
        {
            var query = AllCustomers.AsEnumerable();

            if (minSpent.HasValue)
                query = query.Where(c => c.TotalSpent >= minSpent.Value);

            if (minOrders.HasValue)
                query = query.Where(c => c.TotalOrders >= minOrders.Value);

            var results = query.OrderByDescending(c => c.TotalSpent).ToList();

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
