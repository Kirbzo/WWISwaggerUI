using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Service;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesTrackerController : ControllerBase
    {

        private readonly ISalesTrackerService _salesTrackerService;
        public record CustomerSummeryDTO(string Name, string Company, int TotalOrders, decimal TotalSpent);

        public SalesTrackerController(ISalesTrackerService salesTrackerService)
        {
            _salesTrackerService = salesTrackerService;
        }

        [HttpGet]
        public async Task<ActionResult<CustomerTrackerResponse>> GetCustomers([FromQuery] decimal? minSpent, [FromQuery] int? minOrders)
        {
            if (minSpent < 0 || minOrders < 0) 
            {
                return BadRequest(new { message = "The Filtered Values Cannot be negative, please enter a positive number" });
            }

            var response = await _salesTrackerService.GetFilteredCustomersAsync(minSpent, minOrders);
            return Ok(response);


        }
    }
}
