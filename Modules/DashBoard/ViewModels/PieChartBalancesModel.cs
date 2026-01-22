using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class PieChartBalancesModel
    {
        public List<CurrenciesModel> CurrenciesModels { get; set; }
    }

    public class CurrenciesModel
    {
        public string? Name { get; set; }
        public bool ColorByPoint { get; set; }
        public List<DataModel> Data { get; set; }
    }

    public class DataModel
    {
        public string? Name { get; set; }
        public string? Color { get; set; }
        public decimal? Y { get; set; }
    }

}
