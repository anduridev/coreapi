using Newtonsoft.Json;

namespace Core.API.Modules.Wallet.ViewModel
{
    public class Bank
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? AccountOrIbanNumber { get; set; }
        public string? RoutingNumber { get; set; }
        public string? SwiftOrBicCode { get; set; }
        public string? PostalCode { get; set; }
        public string? Reference { get; set; }
        public string? AccountName { get; set; }
        public string? BeneficiaryReferenceNumber { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? AccountStatus { get; set; }
        public string? Remarks { get; set; }

    }

    public class BankApiResponse
    {
        public BankAddress BankAddress { get; set; }
        public string? BankName { get; set; }
        public string? AccountHolderName { get; set; }
        public string? Country { get; set; }
        public string? Bic { get; set; }
        public string? AccountNumber { get; set; }
        public List<RoutingCode> RoutingCodes { get; set; }
    }

    public class BankAddress
    {
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
    }

    public class RoutingCode
    {
        public string? Value { get; set; }
        public string? Type { get; set; }
    }

}
