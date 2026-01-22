namespace Core.API.Modules.Wallet.ViewModel
{
    public class RewardWallet
    {
        public string? SourceWallet { get; set; }
        public string? Coin { get; set; }
        public string? Network { get; set; }
        public decimal XpAmount { get; set; }
        public string? SourceType { get; set; }
    }
}
