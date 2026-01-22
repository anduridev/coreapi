namespace Core.API.Modules.Memberships.ViewModel
{

    public class ExchangeTicker
    {
        public string? ExchangeCurrency { get; set; }
    }

    public class ConfigurationVm
    {
        public bool? FetchFromExchange { get; set; }
        public decimal? FixedValue { get; set; }
    }

    public class AdminSweepAddress
    {
        public string? AddressType { get; set; }
        public string? VaultId { get; set; }
        public string? Coin { get; set; }
        public string? NetWork { get; set; }
        public string? Address { get; set; }

        public string? NetworkId { get; set; }
        public string? NativeGasAmount { get; set; }
    }

    public class ApprovalClass
    {
        public bool IsCryptoWithdrawAdminApprovalRequired { get; set; }

    }
    public class TransactionsData
    {
        public string? TxId { get; set; }
        public decimal? RateInBase { get; set; }
        public decimal? Price { get; set; }
        public string? TxSource { get; set; }
        public string? TxSubType { get; set; }
        public string? TxType { get; set; }
        public string? status { get; set; }
        public string? txRefId { get; set; }
        public string? SourceWallet { get; set; }
    }

    public class WithdrawalGas
    {
        public string? ValutId { get; set; }
        public string? WalletAddress { get; set; }
        public string? NetWork { get; set; }
    }
    public class MetfaOneCoinValues
    {
        public Results[]? result { get; set; }
    }
    public class Results
    {
        public string? p { get; set; }
    }
}
