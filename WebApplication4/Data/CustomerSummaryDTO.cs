namespace WebApplication4.Data
{
    public class CustomerSummaryDTO
    {

        public string Name { get; set; }
        public string Company { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        
        
    }

    public class CustomerTrackerResponse
    {
        public string Message { get; set; }
        public int Count { get; set; }
        public List<CustomerSummaryDTO> Customers { get; set; } = new();
    }
}
