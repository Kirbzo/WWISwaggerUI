using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using static WebApplication4.Controllers.SalesTrackerController;

namespace WebApplication4.Service
{


    public interface ICustomerService
    {
        Task<CustomerTrackerResponse> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders);

    }

    public class SalesTrackerService : ISalesTrackerService
    {
        private readonly WwiDbContext _context;

        public SalesTrackerService(WwiDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerTrackerResponse> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders)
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
                .Select(c => new CustomerSummaryDTO
                {
                    Name = c.Name,
                    Company = c.Company,
                    TotalOrders = c.TotalOrders,
                    TotalSpent = c.TotalSpent
                })
                .ToListAsync();

            if (!results.Any())
            {
                return new CustomerTrackerResponse
                {

                    Message = "No customers meet the chosen filter criteria.",
                    Count = 0,
                    Customers = results
                };
            }

            return new CustomerTrackerResponse
            {
                Message = "Success",
                Count = results.Count,
                Customers = results
            };

        }
    }
}
    

