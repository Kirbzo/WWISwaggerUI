using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Models;

namespace WebApplication4.Repositories
{

    public interface ISalesTrackerRepository
    {
        Task<List<CustomerSummaryDTO>> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders);
    }
    public class SalesTrackerRepoistory : ISalesTrackerRepoistory
    {
        private readonly WwiDbContext _context;

        public SalesTrackerRepoistory(WwiDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerSummaryDTO>> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders)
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

            return await query
                .OrderByDescending(c => c.TotalSpent)
                .Select(c => new CustomerSummaryDTO
                {
                    Name = c.Name,
                    Company = c.Company,
                    TotalOrders = c.TotalOrders,
                    TotalSpent = c.TotalSpent
                })
                .ToListAsync();
        }

    }
}
