namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class GlobalMarketDataModel
    {
        public GlobalMarketDataDetails Data { get; set; }
    }
    public class GlobalMarketDataDetails
    {
        public MarketCapOrVolume total_market_cap { get; set; }
        public MarketCapOrVolume total_volume { get; set; }
        public MarketCapPercentage market_cap_percentage { get; set; }
    }
    public class MarketCapOrVolume
    {
        public double Usd { get; set; }
        public double Btc { get; set; }
        public double Eth { get; set; }
        public double Usdc { get; set; }
        public double Usdt { get; set; }
        public double Eur { get; set; }
        public double Gbp { get; set; }
        public double Chf { get; set; }
    }

    public class MarketCapPercentage
    {
        public double Btc { get; set; }
        public double Eth { get; set; }
        public double Usdt { get; set; }
    }
}
