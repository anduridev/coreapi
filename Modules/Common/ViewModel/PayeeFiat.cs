
using Core.API.Modules.Common.ViewModel;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PayeeFiat : Payee
    {
        public string? AccountType { get; set; }
        public string? BankAccountType { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "FirstName must have min length of 1 and max length of 100")]
        public string? FirstName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Email must have min length of 1 and max length of 100")]

        public string? LastName { get; set; }
        public string? BusinessName { get; set; }
        public string? FullName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Email must have min length of 1 and max length of 100")]

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? MiddleName { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? DateOfBirth { get; set; }
        public string? BankName { get; set; }
        public string? BankCountry { get; set; }
        public string? BSBNumber { get; set; }
        public string? BankCode { get; set; }
        public string? Line1 { get; set; }     
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }    
        public string? BusinessRegistrationNo { get; set; }
        public string? BusinessType { get; set; }
        public string? PaymentType { get; set; }
        public string? TransferType { get; set; }
        public string? ModifiedBy { get; set; }
        public string? BusinessRegistrationNumber { get; set; }
        public string? IBAN { get; set; }
        public string? AccountNumber { get; set; }
        public string? ABARoutingCode { get; set; }
        public string? BIC { get; set; }
        public string? SwiftRouteBICNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? RouteNumber { get; set; }
        public string? SortCode { get; set; }
        public string? ClearingNumber { get; set; }
        public string? HolderName { get; set; }
        public string? SwiftBIC { get; set; }
        public string? BranchCode { get; set; }
        public string? WalletSource { get; set; }
        public string? BankBranch { get; set; }
        public string? PhoneCode { get; set; }
        public string? SwiftOrBicCode { get; set; }
        public string? UKShortCode { get; set; }
        public string? PaymentAccountType { get; set; }
        public string? Relation { get; set; }
        public string? Metadata { get; set; }
      
        public FrontBackImage? FrontImage { get; set; }
        public FrontBackImage? BackImage { get; set; }
        public bool? StableCoinPayout { get; set; }
        public bool? IsOnTheGo { get; set; }
        public string? Street { get; set; }

        public string? BankAddress { get; set; }

        public string? BankCity { get; set; }

        public string? BankPostalCode { get; set; }
        public string? RemittancePurpose { get; set; }
        public bool? IsEditable { get; set; }
        public Dictionary<string, string>? PaymentInfo { get; set; }

    }
    public class FrontBackImage
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
    }

    public class CoolingPeriodConfig
    {
        //public string? IsCoolingPeriod { get; set; }  // will contain a string like "01:00:00"
        public string? CoolingPeriod { get; set; }
    }



    public class PayeeFiatDetails
    {


        //public Guid Id { get; set; }
        //public Guid CustomerId { get; set; }
        //public string? FavouriteName { get; set; }
        //public string? TransferType { get; set; }
        //public string? FirstName { get; set; }
        //public string? LastName { get; set; }
        //public string? MiddleName { get; set; }
        //public string? FullName { get; set; }
        //public DateTime? BirthDate { get; set; }
        //public string? IBAN { get; set; }       
        //public string? Network { get; set; }
        //public string? AddressType { get; set; }
        //public string? WalletSource { get; set; } 
        //public string? DocumentType { get; set; }
        //public string? DocumentNumber { get; set; }
        //public FrontBackImage? FrontImage { get; set; }
        //public FrontBackImage? BackImage { get; set; }
        //public string? BusinessRegistrationNo { get; set; }
        //public string? BusinessType { get; set; }
        //public string? BusinessRegistrationNumber { get; set; }
        //public string? PaymentType { get; set; }
        //public string? WhiteListState { get; set; } 
        /*public string? WhiteListRemarks { get; set; } 
        public string? CreatedBy { get; set; }
        public string? RejectReason { get; set; }
        public RecordStatus? Status { get; set; }*/
        //public string? PhoneCode { get; set; }
        //public string? SwiftOrBicCode { get; set; }
        //public string? UKShortCode { get; set; } 
        //public string? Walletaddress { get; set; } 
        //public string? BankBranch { get; set; }
        //public bool? StableCoinPayout { get; set; }
        //public string? OtherWallet { get; set; }

        public Dictionary<string, string>? RecipientDetails { get; set; }
        public Dictionary<string, string>? AddressDetails { get; set; }
        public Dictionary<string, object>? KycDetails { get; set; }
        public Dictionary<string, string>? PaymentInfo { get; set; }
        public string? Note { get; set; }
        public string? Status { get; set; }
        public string? WhiteListState { get; set; }
        public string? RejectReason { get; set; }
        public bool IsEditable { get; set; }
        public bool StableCoinPayout { get; set; }
        public Guid Id { get; set; }
        public Dictionary<string, string>? ProviderDetails { get; set; }
    }
    public class ConditionConfig
    {
        public string? Source { get; set; }
        public string? Key { get; set; }
        public object Equals { get; set; }
    }

    public class FieldConfig
    {
        public string? Field { get; set; }
        public List<ConditionConfig>? Conditions { get; set; }
    }

    public class ProviderConfig
    {
        public string? Provider { get; set; }
        public bool? isEnabled { get; set; }
    }

    public class PayoutCryptoConfig
    {
        public List<ProviderConfig> PayoutCrypto { get; set; }
    }
}
