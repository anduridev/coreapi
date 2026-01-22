namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{
    public class WithdrawalGas
    {
        public string? ValutId { get; set; }
        public string? WalletAddress { get; set; }
        public string? NetWork { get; set; }
        public Guid? TransactionId { get; set; }
    }
}
