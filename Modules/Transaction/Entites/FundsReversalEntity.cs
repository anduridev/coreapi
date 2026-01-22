namespace Core.API.Modules.Transaction.Entites
{
    public class FundsReversalEntity
    {

        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public string? Address { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionType { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public string? Hash { get; set; }
        public string? Attachments { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? State { get; set; }


    }
}
