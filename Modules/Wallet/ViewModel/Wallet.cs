using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Wallet.ViewModel
{
    public class Asset
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? CoinCode { get; set; }
        public string? Image { get; set; }
        public decimal? Amount { get; set; }
        public string? ActionType { get; set; }
        public string? AccountStatus  { get; set; }
        public string? Note  { get; set; }
        public string? Remarks  { get; set; }
        public decimal? MinLimit { get; set; }
        public decimal? MaxLimit { get; set; }
        public string? KycState { get; set; }
        public decimal? AccountCreationFee { get; set; }
        public Guid? ProductId { get; set; }
        public decimal? AmountInBase { get; set; }

    }

    public class Vault
    {
        public Guid? Id { get; set; }
        [Required(ErrorMessage = "vault name is required.")]
        public string Name { get; set; }
        public string? Metadata { get; set; }
    }

    public class VaultDetails : Vault
    {
        public decimal? TotalBalanceInUsd { get; set; }
        public List<Asset>? Assets { get; set; }
    }

    public class WalletDetails
    {
        public Guid? WalletId { get; set; }
        public Guid? VaultId { get; set; }
        public string? WalletLabel { get; set; }
        public string? Network { get; set; }
        public string? AssetType { get; set; }
        public string? Currency { get; set; }
        public string? AccNoOrCryptoAddress { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public decimal? TotalBalanceInUsd { get; set; }
    }

    public class WalletTransactions
    {
        public Guid? TransactionId { get; set; }
        public string? TxRef { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Action { get; set; }
        public decimal? Amount { get; set; }
        public string? TxWallet { get; set; }
        public string? State { get; set; }
        
    }

    public class VaultSummary
    {
        public decimal TotalInBaseAmount { get; set; }
        public List<VaultDetails>? Wallets { get; set; }
    }

    public class AssetDetails : Asset
    {
        public string? Address { get; set; }
        public string? Network { get; set; }
        public string? Type { get; set; }
        public decimal? AmountInBase { get; set; }
        public decimal? MinLimit { get; set; }
        public decimal? MaxLimit { get; set; }
        public string? Remarks { get; set; }
    }

    public class FiatAssets
    {
        public decimal TotalBalanceInUSD { get; set; }
        public List<Asset>? Assets { get; set; }
    }

    public class CryptoWallets
    {
        public Guid? Id { get; set; }
        public string? Address { get; set; }
        public string? Network { get; set; }
        public decimal? AmountInBase { get; set; }
        public string? Asset { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? VaultId { get; set; }
        public string? Status { get; set; }
        public string? Image { get; set; }


    }
    public class CryptoWalletModel
    {
        public Guid? Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? WalletCode { get; set; }       
        public string? Network { get; set; }         
        public string? Address { get; set; }           
        public DateTime? CreatedDate { get; set; }
        public string? CurrencyType { get; set; }    
    }

}