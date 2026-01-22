namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class CryptoSweepingEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? TransactionId { get; set; }
        public decimal? Amount { get; set; }
        public string? SourceVaultAccountId { get; set; }
        public string? SourceAddress { get; set; }
        public string? DestinationAddress { get; set; }
        public string? WalletCode { get; set; }
        public string? Network { get; set; }
        public string? CoinNetworkId { get; set; }
        public string? State { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        public string? TransactionHash { get; set; }
        public string? ContractAddress { get; set; }
        public bool IsGasFilled { get; set; }
        public string? DestinationVaultId { get; set; }
        public int? RetryCount { get; set; }

    }
}
