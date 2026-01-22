namespace Core.API.Modules.Transaction.Entites
{
    public class FiatSweepingEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid TransactionId { get; set; }

        public DateTime? TxDate { get; set; }
        public decimal? Amount { get; set; }
        public string? SourceAddress { get; set; }
        public string? DestinationAddress { get; set; }
        public string? FromCurrency { get; set; }
        public string? ToCurrency { get; set; }
        public string? TransactionReference { get; set; }
        public int? RetryCount { get; set; }
        public string? State { get; set; }
        public string? Provider { get; set; }
        public string? ProviderState { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

}
