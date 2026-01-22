using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CryptoAndFiatChartVM
    {
        public Dictionary<string?, MonthlyChartVM> MonthlyChartVM { get; set; }
    }

    public class MonthlyChartVM
    {
        public string? name { get; set; }
        public double yAxis { get; set; }
        public string? drilldown { get; set; }
        public string? color { get; set; }
        public string? type { get; set; }
        public List<WeeklyChartVM> WeeklyChartVM { get; set; }
    }
    public class WeeklyChartVM
    {
        public string? name { get; set; }
        public double yAxis { get; set; }
        public string? drilldown { get; set; }
        public string? color { get; set; }
        public string? type { get; set; }
        public List<DailyChartVM> DailyChartVM { get; set; }

    }

    public class DailyChartVM
    {
        public string? name { get; set; }
        public double yAxis { get; set; }
        public string? drilldown { get; set; }
        public string? color { get; set; }
        public string? type { get; set; }
        public List<WeeklyChartVM> WeeklyChartVM { get; set; }
    }
    public class CoinBaseChartVM
    {
        public string? name { get; set; }
        public double yAxis { get; set; }
        public string? drilldown { get; set; }
        public string? color { get; set; }
        public string? type { get; set; }
    }
}
