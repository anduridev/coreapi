using Core.API.Modules.Common.ViewModel;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PayeesList : Payee
    {
        public string? Name { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? BankName { get; set; }
        public string? Type { get; set; }
        public string? WhiteListStatus { get; set; }
        public string? RoutingNumber { get; set; }      
        public string? AccountNumber { get; set; }      
        public string? IFSCCode { get; set; }      
        public string? RouteNumber { get; set; }      
        public string? SortCode { get; set; }      
        public string? ClearingNumber { get; set; }      
        public string? SwiftOrBicCode { get; set; }      
        public string? SwiftBIC { get; set; }      
        public string? IBAN { get; set; }      
        public List<CasesList>? CaseIds { get; set; }
        public string? AMLStatus { get; set; }
        public string? RiskScoreProvider { get; set; }
        public decimal? Riskscore { get; set; }
    }
    public class CasesList
    {
        public Guid CaseId { get; set; }
        public string? CaseNumber { get; set; }
    }
}
