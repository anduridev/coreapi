using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class MarketDataEntity
    {
        public Guid Id { get; set; } 
        public string? WalletName { get; set; } 
        public string? WalletCode { get; set; } 
        public decimal? ClosingRate { get; set; } 
        public decimal? Volume { get; set; }
        public decimal? H_24h { get; set; } 
        public decimal? L_24h { get; set; } 
        public decimal? MarketCap { get; set; }
        public decimal? PercentChange_24h { get; set; }
        public DateTime? Date { get; set; } 
        public string? Logo { get; set; }
        public string? SparkLine { get; set; } 
    }
}
