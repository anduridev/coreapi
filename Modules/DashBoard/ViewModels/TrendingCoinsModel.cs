using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class TrendingCoinsModel
    {
        public string? CoinName { get; set; }
        public decimal? Price { get; set; }
        public string? MarketCap { get; set; }
        public string? CoinId { get; set; }
        public string? CoinSymbol { get; set; }
    }
    public class TrendingCoinsApiResponse
    {
        public List<CoinItem> Coins { get; set; }
    }
    public class CoinItem
    {
        public CoinData Item { get; set; }
    }
    public class CoinData
    {
        public string? coin_id { get; set; }
        public string? name { get; set; }
        public string? Symbol { get; set; }
        public DataContent Data { get; set; }
    }
    public class DataContent
    {
        public decimal Price { get; set; }
        public string? market_cap { get; set; }
    }
}
