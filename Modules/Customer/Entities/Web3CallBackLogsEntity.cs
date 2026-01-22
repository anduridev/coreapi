namespace Core.API.Modules.Customer.Entities
{
    public class Web3CallBackLogsEntity
    {
        public Guid Id { get; set; }
        public string? AppName { get; set; }
        public string? Type { get; set; }
        public string? TxHash { get; set; }
        public decimal? Amount { get; set; }
        public string? Payload { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
