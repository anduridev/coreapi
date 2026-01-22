using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel
{
    public class KycDetails
    {
        public Guid Id { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "FirstName must have min length of 1 and max Length of 100")]
        public string? FirstName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "LastName must have min length of 1 and max Length of 100")]
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? DocExpireDate { get; set; }
        public DateTime? DocIssueDate { get; set; }
        public string? DocNumber { get; set; }
        public string? IdIssuingCountry { get; set; }
        public string? Metadata { get; set; }
        public DateTime? KycCreatedDate { get; set; }
        public Addresses? AddressDetails { get; set; }
        public string? PhoneNo { get; set; }
        public string? PhoneCode { get; set; }
        public string? Country { get; set; }
        public string? Email { get; set; }
        public string? KycState { get; set; }
        public string? KycRemarks { get; set; }
    }

    public class KybDetails
    {
        public Guid Id { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "CompanyName must have min length of 1 and max Length of 100")]
        public string? CompanyName { get; set; }
        public string? Country { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Metadata { get; set; }
        public List<KybDocs>? Documents { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public string? Website { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FlatNumber { get; set; }
        public string? Street { get; set; }
        public string? State { get; set; }
        public string? BuildingNumber { get; set; }
        public string? Town { get; set; }
        public string? PostCode { get; set; }
        public DateTime? DateofIncorporation { get; set; }
        public bool? IsDefault { get; set; }
        public string? Line2 { get; set; }
    }

    public class CustomerKycDocument
    {
        public string? FrontImage { get; set; }
        public string? HandHoldingImage { get; set; }
        public string? SingatureImage { get; set; }
        public string? BackDocImage { get; set; }
        public string? DocumentType { get; set; }
        public string? SelfieImage { get; set; }
        public string? Number { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? DocIssueDate { get; set; }
    }

    public class KycDocument : CustomerKycDocument
    {
        public Guid Id { get; set; }
    }

    public class KybDocs
    {
        public Guid Id { get; set; }
        public string? DocType { get; set; }
        public string? Url { get; set; }
        public string? RecordStatus { get; set; }
        public int? Recorder { get; set; }
        public string? Number { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class CompanyOfficial
    {
        public Guid Id { get; set; }
        public string? UboPosition { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Firstname must have min length of 1 and max Length of 100")]
        public string? Firstname { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Lastname must have min length of 1 and max Length of 100")]
        public string? Lastname { get; set; }
        public string? MiddleName { get; set; }
        public DateTime? Dob { get; set; }
        public string? PhoneNumber { get; set; }
        public string? RecordStatus { get; set; }
        public string? PhoneCode { get; set; }
        public string? PositionWithCompany { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Email must have min length of 1 and max Length of 100")]
        public string? Email { get; set; }
        public string? CompanyName { get; set; }
        public string? RegistrationNumber { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Country must have min length of 1 and max Length of 100")]
        public string? Country { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public string? Note { get; set; }
        public decimal? ShareHolderPercentage { get; set; }
        public UboDocDetails? DocDetails { get; set; }
    }

    public class CustomerKyc : KycDetails
    {

    }

    public class CompanyKyb
    {
        public Guid Id { get; set; }
        public string? CompanyName { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Country { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public List<KybDocuments>? kybDocs { get; set; }
        //  public Addresses? AddressDetails { get; set; }
        public string? Website { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FlatNumber { get; set; }
        public string? Street { get; set; }
        public string? State { get; set; }
        public string? BuildingNumber { get; set; }
        public string? Town { get; set; }
        public string? PostCode { get; set; }
        public DateTime? DateofIncorporation { get; set; }
        public bool? IsDefault { get; set; }
        public string? Line2 { get; set; }
        public string? KycState { get; set; }
        public string? KycRemarks { get; set; }
    }

    public class Addresses
    {
        public Guid Id { get; set; }
        //[StringLength(100, MinimumLength = 1, ErrorMessage = "FirstName must have min length of 1 and max Length of 100")]
        //public string? FirstName { get; set; }
        //[StringLength(100, MinimumLength = 1, ErrorMessage = "LastName must have min length of 1 and max Length of 100")]
        //public string? LastName { get; set; }
        public string? FavoriteName { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        //public string? Town { get; set; }
        public string? PostalCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneCode { get; set; }
        public string? Email { get; set; }
        public string? street { get; set; }
        public string? postCode { get; set; }
        public string? buildingNumber { get; set; }
        public string? subStreet { get; set; }
        public string? town { get; set; }
    }

    public class Ubo
    {
        public Guid Id { get; set; }
        public string? UboPosition { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? PhoneCode { get; set; }
        public string? PositionWithCompany { get; set; }
        public string? CompanyName { get; set; }
        public string? RegistrationNumber { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public string? Country { get; set; }
        public string? Note { get; set; }
        public decimal? ShareHolderPercentage { get; set; }
        public UboDocDetails DocDetails { get; set; }
    }

    public class UboDocDetails
    {
        public Guid Id { get; set; }
        public string? FrontImage { get; set; }
        public string? BackImage { get; set; }
        public string? Type { get; set; }
        public string? Number { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? ProfileImage { get; set; }
    }

    public class Kyc
    {
        public CustomerKyc? CustomerKycDetails { get; set; }
        public List<KycDocument>? KycDocInfo { get; set; }
        public List<SimplifiedQuestionSection> Questionaries { get; set; } = new();
    }
    public class SimplifiedQuestionSection
    {
        public List<SimplifiedQuestionItem> Items { get; set; } = new();
    }
    public class SimplifiedQuestionItem
    {
        public string? Title { get; set; }
        public string? Value { get; set; }
    }
    public class Kyb
    {
        public CompanyKyb? BusinessCustomerDetails { get; set; }
        public List<Ubo>? Ubos { get; set; }
        public List<Ubo>? Directors { get; set; }
        public List<Ubo>? Shareholder { get; set; }
        public List<Ubo>? Representative { get; set; }
        public List<SimplifiedQuestionSection> Questionaries { get; set; } = new();
    }


}