using WebApplication4.Data;

namespace WebApplication4.Service
{
    public interface ISalesTrackerService
    {
        Task<CustomerTrackerResponse> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders);
    }
}
