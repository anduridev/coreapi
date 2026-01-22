namespace Core.API.Modules.Wallet.ViewModel
{
    public class Crypto
    {
        public Guid? CryptorWalletId { get; set; }
        public Guid? PayeeId { get; set; }
        public decimal? Amount { get; set; }
        public string? Metadata { get; set; }

    }

    public class CryptoWithdrawSummary : Crypto
    {
        public string? WalletCode { get; set; }
        public string? Network { get; set; }
        public string? WalletAddress { get; set; }
        public decimal? Fee { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Timer { get; set; }
    }

   
}
