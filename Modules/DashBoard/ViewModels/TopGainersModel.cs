
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class TopGainersModel
    {
        public Guid Id { get; set; }
        public string? Symbol { get; set; }
        public string? Name { get; set; }
        public string? Image { get; set; }
        public decimal? current_price { get; set; }
        public decimal? market_cap { get; set; }
        public int market_cap_rank { get; set; }
        public decimal? high_24h { get; set; }
        public decimal? low_24h { get; set; }
        public SparklineIn7d sparkline_in_7d { get; set; }
    }

    public class SparklineIn7d
    {
        [JsonProperty("price")]
        public List<decimal> price { get; set; }
    }

}
