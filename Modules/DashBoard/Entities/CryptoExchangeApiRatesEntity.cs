using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class CryptoExchangeApiRatesEntity
    {
        public Guid Id { get; set; }
        public string? Currency { get; set; }
        public decimal? OneCoinValue { get; set; }
        public string? Type { get; set; }
        public DateTime? Date { get; set; }
    }
}