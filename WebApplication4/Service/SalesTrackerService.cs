using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Repositories;
using static WebApplication4.Controllers.SalesTrackerController;

namespace WebApplication4.Service
{


    public interface ISalesTrackerService
    {
        Task<CustomerTrackerResponse> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders);

    }

    public class SalesTrackerService : ISalesTrackerService
    {
        private readonly ISalesTrackerRepoistory _repository;

        public SalesTrackerService(ISalesTrackerRepoistory repository)
        {
            _repository = repository;
        }

        public async Task<CustomerTrackerResponse> GetFilteredCustomersAsync(decimal? minSpent, int? minOrders)
        {
            
            var results = await _repository.GetFilteredCustomersAsync(minSpent, minOrders);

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
    

