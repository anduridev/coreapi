using System.ComponentModel.DataAnnotations;

using Address = Core.API.Modules.Common.ViewModel.Address;
namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel
{
    public class KycKybSummary
    {
        public string? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? Type { get; set; }
        public string? Info { get; set; }
        public string? Email { get; set; }
        public string? Country { get; set; }
        public string? Status { get; set; }
        public DateTime? SubmittedOn { get; set; }
        public DateTime? ReviewedOn { get; set; }
        public string? ReviewedBy { get; set; }
        public string? RiskLevel { get; set; }
        public string? Action { get; set; }
    }

    public class KycKybSummaryViewModel
    {
        public OverviewSection? Overview { get; set; }
        public KycSection? KycDetails { get; set; }
        public KybSection? KybDetails { get; set; }
        public VerificationSection? Verification { get; set; }
        public ComplianceAutomationSection? Compliance { get; set; }
        public AttachmentsSection? Attachments { get; set; }
        public List<AuditTrailEntry>? AuditTrail { get; set; }
    }
    public class OverviewSection
    {
        public string? CustomerName { get; set; }
        public string? VerificationType { get; set; }
        public Guid CustomerId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Country { get; set; }
        public DateTime SubmittedOn { get; set; }
        public string? CurrentStatus { get; set; }
        public string? RiskLevel { get; set; }
    }
    public class KycSection
    {
        public string? FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? NationalIdOrPassportNumber { get; set; }
        public AddressViewModel? Address { get; set; }
        public string? DocumentType { get; set; }
        public List<DocumentFile>? UploadedDocuments { get; set; }
        public string? SelfieUrl { get; set; }
        public string? VerificationMethod { get; set; }
        public string? VerificationResult { get; set; }
    }
    public class KybSection
    {
        public string? BusinessName { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? BusinessType { get; set; }
        public string? RegistrationCountry { get; set; }
        public string? TaxIdOrVatNumber { get; set; }
        public List<UboDetail>? UboList { get; set; }
        public List<DirectorDetail>? Directors { get; set; }
        public AddressViewModel? BusinessAddress { get; set; }
        public List<DocumentFile>? UploadedDocuments { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? AmlSanctionResult { get; set; }
    }
    public class UboDetail
    {
        public string? Name { get; set; }
        public double OwnershipPercentage { get; set; }
        public string? Nationality { get; set; }
    }

    public class DirectorDetail
    {
        public string? Name { get; set; }
        public string? Role { get; set; }
        public string? IdProof { get; set; }
    }
    public class AddressViewModel
    {
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Zip { get; set; }
        public string? Country { get; set; }
    }
    public class VerificationSection
    {
        public string? ReviewerName { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? VerificationStatus { get; set; }
        public string? ReviewerComments { get; set; }
        public List<AuditLogEntry>? AuditLogs { get; set; }
        public bool CanRequestMoreInfo { get; set; }
    }
    public class ComplianceAutomationSection
    {
        public string? SanctionsCheckResult { get; set; }
        public string? PepCheckResult { get; set; }
        public string? WatchlistCheckResult { get; set; }
        public int? SystemScore { get; set; }
        public string? RiskLevel { get; set; }
    }
    public class AttachmentsSection
    {
        public List<DocumentFile>? UploadedIds { get; set; }
        public List<DocumentFile>? ProofOfAddress { get; set; }
        public List<DocumentFile>? CompanyDocuments { get; set; }
        public string? FaceVerificationScreenshot { get; set; }
        public bool CanDownloadAllAsZip { get; set; }
    }

    public class DocumentFile
    {
        public string? FileName { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }
    }
    public class AuditTrailEntry
    {
        public string? Action { get; set; }
        public string? User { get; set; }
        public DateTime DateTime { get; set; }
        public string? Remarks { get; set; }
    }

    public class AuditLogEntry
    {
        public string? Action { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Comment { get; set; }
    }
    public class CustomerKycDocument
    {
        public string? FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? NationalID { get; set; } 
        public string? FrontImage { get; set; }
        public string? HandHoldingImage { get; set; }
        public string? SingatureImage { get; set; }
        public string? BackDocImage { get; set; }
        public string? DocumentType { get; set; }
        public string? SelfieImage { get; set; }
        public string? Number { get; set; }
        public string? VerificationResult { get; set; }
    }
    public class KycInfoData
    {
        public CustomerKyc? OverviewSection { get; set; }
        public List<KycDocument>? KYC { get; set; }
        public CompanyKyb? KYB { get; set; }
        public VerificationSectionDetails? VerificationSection { get; set; }

    }
    public class VerificationSectionDetails
    {
        public string? ReviewerName { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? VerificationStatus  { get; set; }
        public string? Notes { get; set; }
        public string? AuditLogsReviews { get; set; }
    }
    public class Address
    {
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZIPCode { get; set; }
        public string? Country { get; set; }
    }
    public class CustomerKyc : KycDetails
    {

    }
    public class KycDetails
    {
        public Guid Id { get; set; }
        public string? CustomerName { get; set; }
        public string? VerificationType { get; set; }
        public string? CustomerID { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? Country { get; set; }
        public DateTime? SubmittedOn { get; set; }
        public string? CurrentStatus { get; set; }
        public string? RiskLevel { get; set; }

    }
    public class KycDocument : CustomerKycDocument
    {
        public Guid Id { get; set; }
        public List<Address>? addresses { get; set; }

    }

    public class KybData
    {
        public CustomerKyc? OverviewSection { get; set; }
        public List<KycDocument>? KYC { get; set; }
        public VerificationSectionDetails? VerificationSection { get; set; }
        public CompanyKyb? KYB { get; set; }
        public List<Ubo>? Ubos { get; set; }
        public List<Ubo>? Directors { get; set; }
        public List<Ubo>? Shareholder { get; set; }
        public List<Ubo>? Representative { get; set; }
    }
    public class CompanyKyb
    {
        public Guid Id { get; set; }


        public string? BusinessName { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? BusinessType { get; set; }
        public string? Country { get; set; }
        public string? WebsiteURL { get; set; }

        public string? CompanyName { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public List<KybDocuments>? kybDocs { get; set; }
        public Address? AddressDetails { get; set; }        
    }
    public class KycDocDetaails
    {
        public Guid Id { get; set; }
        public string? DocType { get; set; }
        public int? Recorder { get; set; }
        public string? Url { get; set; }
    }

    public class KybDocuments : KycDocDetaails
    {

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
    public class CompanyKybDetails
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

}