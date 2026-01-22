namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class WithdrawlPending
    {
        public Guid? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public Guid? WalletId { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public decimal? TransactionBalance { get; set; }
        public decimal? WalletAmount { get; set; }
        public decimal? BalanceDifference { get; set; }
    }
}
