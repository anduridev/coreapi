namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class Transactions
    {
        public Guid Id { get; set; }
        public string? TxId { get; set; }
        public DateTime? Date { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Wallet { get; set; }
        public string? Network { get; set; }
        public string? Amount { get; set; }
        public decimal? Fee { get; set; }
        public decimal? NetAmount { get; set; }
        public string? Address { get; set; }
        public string? AdminStatus { get; set; }
        public string? AccountName { get; set; }
        public string? Description { get; set; }
        public string? Remarks { get; set; }
        public string? HashId { get; set; }
        public string? Status { get; set; }
        public string? MerchantName { get; set; }
        public string? IsFiatOrCrypto { get; set; }
        public string? TxSubtype { get; set; }
        public string? TransactionReference { get; set; }
        public string? Explorer { get; set; }
        public string? TxWith { get; set; }
        public decimal? PostSettlementAmount { get; set; }
        public DateTime? PostSettlementDate { get; set; }
        public string? Action { get; set; }
        public string? ActionType { get; set; }


        public bool IsWhiteListed { get; set; }

    }
}