namespace Core.API.Modules.Wallet.ViewModel
{
    public class Dashboard
    {
        public string? Name { get; set; }
        public decimal? Value { get; set; }
        public bool IsCount { get; set; }
    }

    public class FiatBarGraphBalance
    {
        public List<Currencies>? Currencies { get; set; }
    }
    public class Currencies
    {
        public string? Name { get; set; }
        public bool ColorByPoint { get; set; }
        public List<CurrenciesData>? Data { get; set; }
    }

    public class CurrenciesData
    {
        public string? Name { get; set; }
        public string? Color { get; set; }
        public decimal? Y { get; set; }
    }
    public class PieChartBalances
    {
        public List<Currencies>? Currencies { get; set; }
    }

}
