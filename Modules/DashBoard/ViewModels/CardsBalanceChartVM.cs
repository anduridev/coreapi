using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CardsBalanceChartVM
    {
        public List<CoinWiseVM> CoinWiseVM { get; set; }

    }
    public class CoinWiseVM
    {
        public string? Name { get; set; }
        public double YAxis { get; set; }
        public string? DrillDown { get; set; }
        public string? Color { get; set; }
        public string? Type { get; set; }
    }
}