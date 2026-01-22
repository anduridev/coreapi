namespace Core.API.Modules.Transaction.Entites
{
    public class ActivationCodesEntity
    {
        public Guid Id { get; set; }
        public string? CardNo { get; set; }
        public string? TradeNo { get; set; }
        public string? Values { get; set; }
        public string? Type { get; set; }

        public string? TransactionTime { get; set; }
        public string? ExpirationTime { get; set; }

        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
