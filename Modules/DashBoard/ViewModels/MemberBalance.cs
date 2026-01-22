using System;
using System.Collections.Generic;
using static Yellowblock.Utils.CoinApiGeckoCache;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class MemberBalance
    {
        public Guid CustomerId { get; set; }
        public decimal TotalCryptoValue { get; set; }
        public decimal TotalFiatValue { get; set; }
        public decimal AvargeValue { get; set; }
        public List<CoinGecokCache> CoinAPI { get; set; }

    }
}
