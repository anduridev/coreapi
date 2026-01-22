using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class ExchangeFiatAccountsEntity
    {
        public Guid Id { get; set; }
        public Guid ProductPairId { get; set; }
        public string? Name { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public string? BankAddress { get; set; }
        public string? AccountOrIbanNumber { get; set; }
        public string? RoutingNumber { get; set; }
        public string? SwiftOrBicCode { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? BeneficiaryAddress { get; set; }
        public string? BeneficiaryReferenceNumber { get; set; }
        public string? AccountName { get; set; }
        public RecordStatus Status { get; set; }
        public string? PostalCode { get; set; }
    }
}
