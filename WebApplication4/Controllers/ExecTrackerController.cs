using Microsoft.AspNetCore.Mvc;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExecTrackerController : ControllerBase
    {
        public record MonthlyProfit(int Year, int Month, string MonthName, decimal TotalProfit);

        private static readonly List<MonthlyProfit> AllMonthlyProfits = new()
        {
            new(2025,1,"Jan",35000.23m),
            new(2025,2,"Feb",30000.00m),
            new(2025,3,"Mar",28000.90m),
            new(2025,11,"Nov",53000.00m),
            new(2025,12,"Dec",14000.00m),
            new(2026,1,"Jan",43000.35m),
            new(2026,2,"Feb",21000.00m),
        };

        [HttpGet("monthly-profits")]
        public IActionResult GetMontlyProfits([FromQuery] int? year, [FromQuery] int? month, [FromQuery] bool sortbyProfitDec = true)
        {
            var query = AllMonthlyProfits.AsEnumerable();

            if (year.HasValue)
            {
                query = query.Where(m => m.Year == year.Value);
            }

            if (month.HasValue)
            {
                query = query.Where(m => m.Month == month.Value);
            }

            query = sortbyProfitDec 
                ? query.OrderByDescending(m => m.TotalProfit) //If sortbyProfitDec is true then this will run
                : query.OrderBy(m => m.Year).ThenBy(m => m.Month); //Else this will run as its default

            var results = query.ToList();

            if (!results.Any())
            {
                return Ok(new
                {
                    message = "There is no data available for that month/year.",
                    count = 0,
                    months = results
                });
            }

            return Ok(new
            {
                message = "Success",
                count = results.Count,
                months = results
            });
        }
    }
}
