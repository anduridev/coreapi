namespace Core.API.Modules.Wallet.Entites
{
    public class LoyaltyLedgerEntity
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public Guid TransactionId { get; set; }
        public Guid SourceId { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? Amount { get; set; }
        public string? Source { get; set; }
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? SourceType { get; set; }
        public string? TriggerEvent { get; set; }
        public string? Status { get; set; }
    }
}
