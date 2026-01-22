namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class CoinNetworksEntity
    {

        public Guid Id { get; set; }
        public Guid MasterId { get; set; }
        public string? Network { get; set; }
        public decimal? BuyMin { get; set; }
        public decimal? BuyMax { get; set; }
        public decimal? SellMin { get; set; }
        public decimal? SellMax { get; set; }
        public decimal? SwapMin { get; set; }
        public decimal? SwapMax { get; set; }
        public decimal? WithdrawMinValue { get; set; }
        public decimal? WithdrawMaxValue { get; set; }
        public string? DepositNote { get; set; }
        public string? CoinId { get; set; }
        public int? Recorder { get; set; }
        public string? SweepWalletAddress { get; set; }
        public decimal? GasAmount { get; set; }
        public string? Explorer { get; set; }
        public bool? IsDefault { get; set; }
        public string? CoinNetworkId { get; set; }
        public string? KrakenAsset { get; set; }
        public string? KrakenMethod { get; set; }
        public string? SelfSignedToAddress { get; set; }
        public decimal? SelfSignedMaxValue { get; set; }
        public decimal? SelfSignedMinValue { get; set; }
    }
}
