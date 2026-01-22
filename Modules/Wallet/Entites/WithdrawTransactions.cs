namespace Core.API.Modules.Wallet.Entites
{
    public class WithdrawTransactions
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? TransactionId { get; set; }
        public string? PayLoad { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? Status { get; set; }


    }
}
