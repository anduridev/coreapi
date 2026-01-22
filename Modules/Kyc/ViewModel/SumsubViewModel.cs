using Newtonsoft.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Core.API.Modules.Kyc.ViewModel
{
    public class SumsubViewModel
    {
        public string? ApplicantId { get; set; }
        public string? InspectionId { get; set; }
        public string? ApplicantType { get; set; }
        public string? CorrelationId { get; set; }
        public string? LevelName { get; set; }
        public string? SandboxMode { get; set; }
        public string? ExternalUserId { get; set; }
        public string? Type { get; set; }
        public string? ReviewStatus { get; set; }
        public string? ClientId { get; set; }
        public ReviewResult? ReviewResult { get; set; }

        //transaction related
        public string? CreatedAt { get; set; }
        public string? CreatedAtMs { get; set; }
        public string? KytTxnId { get; set; }
        public string? KytDataTxnId { get; set; }
        public string? KytTxnType { get; set; }
    }

    public class ReviewResult
    {
        public string? ModerationComment { get; set; }
        public string? ClientComment { get; set; }
        public string? ReviewAnswer { get; set; }
        public List<string?>? RejectLabels { get; set; }
        public string? reviewRejectType { get; set; }
    }
    public class UserModel
    {
        public string? ExternalUserId { get; set; }
        public string? Type { get; set; }
        public string? Email { get; set; }
        public string? VaultAccountId { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public Guid? CustomerId { get; set; }
    }

    public class DocumentDetails
    {
        public string? id { get; set; }
        public string? createdAt { get; set; }
        public string? createdBy { get; set; }
        public string? key { get; set; }
        public string? clientId { get; set; }
        public string? inspectionId { get; set; }
        public string? externalUserId { get; set; }
        public DocInfo? info { get; set; }
    }

    public class DocInfo
    {
        public string? firstName { get; set; }
        public string? firstNameEn { get; set; }
        public string? lastName { get; set; }
        public string? lastNameEn { get; set; }
        public string? dob { get; set; }
        public string? country { get; set; }
        public List<IdDoc>? idDocs { get; set; }
    }

    public class IdDoc
    {
        public string? idDocType { get; set; }
        public string? country { get; set; }
        public string? firstName { get; set; }
        public string? firstNameEn { get; set; }
        public string? lastName { get; set; }
        public string? lastNameEn { get; set; }
        public string? validUntil { get; set; }
        public string? number { get; set; }
        public string? dob { get; set; }
    }
    public class Proofs
    {
        public Selfie2? SELFIE2 { get; set; }
        public Proofofresidence? PROOF_OF_RESIDENCE { get; set; }
        public Emailverification? EMAIL_VERIFICATION { get; set; }
        public Identity1? IDENTITY { get; set; }
        public Selfie? SELFIE { get; set; }
        public Company? Company { get; set; }
        public string? Obj { get; set; }
    }

    public class Selfie2
    {
        public ReviewResult? reviewResult { get; set; }
        public string? country { get; set; }
        public string? idDocType { get; set; }
        public List<int>? imageIds { get; set; }
        public ImageReviewResults? imageReviewResults { get; set; }
        public bool forbidden { get; set; }
        public object? partialCompletion { get; set; }
        public object? stepStatuses { get; set; }
        public List<object?>? imageStatuses { get; set; }
    }

    public class Proofofresidence
    {
        public ReviewResult? reviewResult { get; set; }
        public string? country { get; set; }
        public string? idDocType { get; set; }
        public List<int>? imageIds { get; set; }
        public ImageReviewResults? imageReviewResults { get; set; }
        public bool forbidden { get; set; }
        public object? partialCompletion { get; set; }
        public object? stepStatuses { get; set; }
        public List<object?>? imageStatuses { get; set; }
    }
   

    public class ImageReviewResults
    {
        [JsonProperty("1225520047")]
        public _1225520047? _1225520047 { get; set; }

        [JsonProperty("15929405")]
        public _15929405? _15929405 { get; set; }

        [JsonProperty("1646514445")]
        public _1646514445? _1646514445 { get; set; }

        [JsonProperty("414279964")]
        public _414279964? _414279964 { get; set; }

        [JsonProperty("1963373157")]
        public _1963373157? _1963373157 { get; set; }
        [JsonProperty("315935577")]
        public _315935577? _315935577 { get; set; }

        [JsonProperty("1801190657")]
        public _1801190657? _1801190657 { get; set; }

    }

    public class Emailverification
    {
        public ReviewResult? reviewResult { get; set; }
        public object? country { get; set; }
        public object? idDocType { get; set; }
        public object? imageIds { get; set; }
        public object? imageReviewResults { get; set; }
        public object? forbidden { get; set; }
        public object? stepStatuses { get; set; }
    }

    public class Selfie
    {
        public ReviewResult? reviewResult { get; set; }
        public string? country { get; set; }
        public string? idDocType { get; set; }
        public List<int>? imageIds { get; set; }
        public ImageReviewResults? imageReviewResults { get; set; }
        public bool forbidden { get; set; }
        public object? partialCompletion { get; set; }
        public object? stepStatuses { get; set; }
        public List<object?>? imageStatuses { get; set; }
    }

    public class Company
    {
        public object? country { get; set; }
        public string? idDocType { get; set; }
        public object? imageIds { get; set; }
        public object? imageReviewResults { get; set; }
        public object? forbidden { get; set; }
        public object? partialCompletion { get; set; }
        public List<StepStatuses>? stepStatuses { get; set; }
    }
    public class StepStatuses
    {
        public string? name { get; set; }
        public string? reviewStatus { get; set; }
        public ReviewResult? reviewResult { get; set; }
        public List<Imageses>? images { get; set; }
    }
    public class Imageses
    {
        public int imageId { get; set; }
        public string? idDocType { get; set; }
        public string? idDocSubType { get; set; }
        public ReviewResult? reviewResult { get; set; }
    }


    public class Identity1
    {
        public ReviewResult? reviewResult { get; set; }
        public string? country { get; set; }
        public string? idDocType { get; set; }
        public List<int>? imageIds { get; set; }
        public ImageReviewResults? imageReviewResults { get; set; }
        public bool forbidden { get; set; }
        public object? partialCompletion { get; set; }
        public object? stepStatuses { get; set; }
        public List<object?>? imageStatuses { get; set; }
    }

    public class _1225520047
    {
        public string? reviewAnswer { get; set; }
    }

    public class _15929405
    {
        public string? reviewAnswer { get; set; }
    }

    public class _1646514445
    {
        public string? reviewAnswer { get; set; }
    }

    public class _1963373157
    {
        public string? reviewAnswer { get; set; }
    }

    public class _414279964
    {
        public string? reviewAnswer { get; set; }
    }

    public class _1801190657
    {
        public string? reviewAnswer { get; set; }
    }

    public class _315935577
    {
        public string? reviewAnswer { get; set; }
    }

    public class _1005175735
    {
        public string reviewAnswer { get; set; }
    }

    public class _10743649
    {
        public string reviewAnswer { get; set; }
    }

    public class _1426484419
    {
        public string reviewAnswer { get; set; }
    }

    public class _1607250965
    {
        public string reviewAnswer { get; set; }
    }

    public class _2022289413
    {
        public string reviewAnswer { get; set; }
    }

    public class KycRequirementConfig
    {
        public string? AccountType { get; set; }
        public string? Requirements { get; set; }
        public string? Provider { get; set; }
    }

    public class FiatApprovals
    {
        public bool IsFiatWithdrawAdminApprovalRequired { get; set; }
        public bool IsFiatDepositAdminApprovalRequired { get; set; }
    }
}
