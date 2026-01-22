namespace Core.API.Modules.Transaction.Entites
{
    public class MerchantTransactionEntity
    {
        public Guid Id { get; set; }

        public string? TxId { get; set; }
        public string? TxTradeNo { get; set; }
        public string? TxRef { get; set; }
        public string? TxSource { get; set; }
        public string? TxType { get; set; }
        public string? TxSubType { get; set; }

        public string? Currency { get; set; }
        public string? Network { get; set; }

        public decimal? BalanceBefore { get; set; }
        public decimal? BalanceAfter { get; set; }

        public string? State { get; set; }
        public int? Status { get; set; }

        public string? Remarks { get; set; }
        public string? Provider { get; set; }

        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
