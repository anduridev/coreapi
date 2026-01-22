using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Entites
{
    public class ProductsEntity
    {
        public Guid Id { get; set; }
        public string? Type { get; set; }
        public string? Provider { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Network { get; set; }
        public string? CoinNetworkId { get; set; }
        public string? CurrencyType { get; set; }
        public string? Logo { get; set; }
        public string? CardType { get; set; }
        public string? ProviderId { get; set; }
        public string? Bin { get; set; }

        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? Assoc { get; set; }
        public string? ConsumptionMethod { get; set; }
        public string? ReviewTime { get; set; }

        public string? State { get; set; }
        public decimal? FreightFee { get; set; }
        public string? AccountNumber { get; set; }
        public string? RoutingNumber { get; set; }
        public string? ReferenceNo { get; set; }
        public string? SwiftRouteBICNumber { get; set; }
        public string? BeneficiaryName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
       
        public RecordStatus? Status { get; set; }
        public int? RecOrder { get; set; }
        public string? Note { get; set; }
        public string? Platforms { get; set; }
        public string? ColorCode { get; set; }
        public string? hexId { get; set; }
        public string? chainId { get; set; }
        public string? decimals { get; set; }
        public string? Remarks { get; set; }
        public string? SourceDeduction { get; set; }
        public bool? IsAllowMultipleCards { get; set; }
        public string? KycRequirements { get; set; }
        public string? KycNote { get; set; }
        public bool? KycRequiredWhileApplyCard { get; set; }
        public bool? EnvelopeNoRequired { get; set; }
        public bool? IsDummyAddress { get; set; }
        public bool? NeedSignforFreezeCard { get; set; }
        public bool? CardSetPinAmountFee { get; set; }
        public bool? CardSetPinNote { get; set; }
        public string? AdditionalDocforActiveCard { get; set; }
        public string? SetPinRequiredDocs { get; set; }
        public string? AppName { get; set; }
        public bool? IsAutoSend { get; set; }
        public bool? IsEnvelopeVerfiy { get; set; }
        public string? ApplicableOperations { get; set; }
        public string? ApplicableFor { get; set; }
        public string? PrimaryCurrency { get; set; }
        public string? DfnsCoinNetwork { get; set; }
        public List<string>? SupportedActions { get; set; }
        public List<string>? SharedFeatures { get; set; }
        public string? TransactionAdditionalFields { get; set; }
        public string? BankFiatAccountId { get; set; }
        public bool? IsFreeCard { get; set; }

    }
}
