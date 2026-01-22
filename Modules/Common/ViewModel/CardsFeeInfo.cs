namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class ConfigurationVm
    {
        public bool? FetchFromExchange { get; set; }
        public decimal? FixedValue { get; set; }
        public string? SupportEmail { get; set; }
    }
    public class ExchangeTicker
    {
        public string? ExchangeCurrency { get; set; }
    }
    public class MetfaOneCoinValues
    {      
        public Results[]? result { get; set; }
    }
    public class Results
    {     
        public string? p { get; set; }
    }

}
