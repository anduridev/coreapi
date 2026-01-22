namespace Core.API.Modules.Wallet.Entites
{
    public class FiatSweepingEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? TransactionId { get; set; }
        public string? Provider { get; set; }
        public string? Currency { get; set; }
        public decimal? Amount { get; set; }
        public string? SourceAccountId { get; set; }
        public string? DestinationAccountId { get; set; }
        public string? State { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? RetryCount { get; set; }
    }
}
