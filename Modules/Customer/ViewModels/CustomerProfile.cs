using Newtonsoft.Json;

namespace Core.API.Modules.Customer.ViewModels
{
    public class CustomerProfile

    {

        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? AccountType { get; set; }
        public string? Role { get; set; }
        public string? Email { get; set; }
        public string? KYCStatus { get; set; }
        public string? Remarks { get; set; }
        public string? ClientSecretKey { get; set; } //need to encrypt the key
        public string? PayeeCompliance { get; set; }
        public string? Currency { get; set; }
        public string? CustomerState { get; set; } //state customer
        public string? DarkThemeLogo { get; set; }
        public string? LightThemeLogo { get; set; }
        public string? Image { get; set; }
        public string? BrandLogo { get; set; }
        public int? CurrentKycState { get; set; }
        public string? KycLevel { get; set; }
        public string? AdminEmail { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneCode { get; set; }
        public string? KYCType { get; set; }
        public bool? AffrontKyc { get; set; }
        public string? Reason { get; set; }
        public Guid? ReferralCustomerId { get; set; }


        public Dictionary<string, object>? Metadata { get; set; } = new();
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? DOB { get; set; }
        public string? ReKYC { get; set; }
        public string? KycRemarks { get; set; }
        public string? Theme { get; set; }
        public string? PooledAccount { get; set; }
        public decimal? PaymentFee { get; set; }
        public string? DocumentState { get; set; }
        public string? PaymentStatus { get; set; }

        public string? ApplicantType { get; set; }
        public string? CurrentUniversity { get; set; }
        public DateTime? IntendedStartDate { get; set; }
        public string? UniversityOrInstitution { get; set; }
        public string? ProgramType { get; set; }
        public string? AdditionalMessage { get; set; }
        public string? Documents { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? DestinationCountry { get; set; }
        public string? CountryOfResidence { get; set; }

        public string? CustomerReferralFullName { get; set; }
        public string? CustomerReferralCode { get; set; }
    }

    public class Configuration
    {
        public bool? FetchFromExchange { get; set; }
        public decimal? FixedValue { get; set; }
        public string? SupportEmail { get; set; }
    }

    public class PayeeCompliance
    {
        [JsonProperty("PayeeCompliance")]
        public string? Value { get; set; }
    }

}
