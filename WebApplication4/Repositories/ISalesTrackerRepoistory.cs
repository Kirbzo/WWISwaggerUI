using WebApplication4.Data;

namespace WebApplication4.Repositories
{
    public interface ISalesTrackerRepoistory
    {
        Task<List<CustomerSummaryDTO>> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders);
    }
}
