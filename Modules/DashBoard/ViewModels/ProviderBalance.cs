using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class ProviderBalances
    {
        public string? Name { get; set; }
        public string? Currency { get; set; }
        public string? Symbol { get; set; }
        public decimal? Balance { get; set; }
    }
    public class SumOfProviderBalance
    {
        public decimal? ToTalSumProviderBalance { get; set; }
        public List<ProviderBalances> providerBalances { get; set; }
    }
}
