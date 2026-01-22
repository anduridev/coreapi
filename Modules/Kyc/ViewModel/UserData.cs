using NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel;
using Newtonsoft.Json;

namespace Core.API.Modules.Kyc.ViewModel
{
    public class UserData
    {
        public string? Id { get; set; }
        public Guid ExternalUserId { get; set; }
        public string? Type { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public Info? Info { get; set; }
        public string? inspectionId { get; set; }
        public FixedInfo? FixedInfo { get; set; }
        public string? UserProfileId { get; set; }
        public string? Obj { get; set; }
        public List<MetaData>? Metadata { get; set; }
        public Guid? TypeId { get; set; }
        public Guid? BenificaryTypeId { get; set; }
        public string? imageidvalue { get; set; }
        public List<QuestionnaireAnswer>? Questionnaires { get; set; }
    }
    public class Info
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Country { get; set; }
        public string? Dob { get; set; }
        public string? gender { get; set; }
        public CompanyInformations? CompanyInfo { get; set; }
        public List<Addresses>? addresses { get; set; }
        public object? IdDocs { get; internal set; }
    }
    public class CompanyInformations
    {
        public string? companyName { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Country { get; set; }
        public string? IncorporatedOn { get; set; }
        public string? Type { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? TaxId { get; set; }
        public string? RegistrationLocation { get; set; }
        public string? Website { get; set; }
        public string? PostalAddress { get; set; }
        public string? LegalAddress { get; set; }
        public List<Beneficiaries>? Beneficiaries { get; set; }
        public Address? Address { get; set; }

    }
    public class Beneficiaries
    {
        public string? applicantId { get; set; }
        public string? id { get; set; }
        public List<string?>? positions { get; set; }
        public List<string>? types { get; set; }
        public string? inRegistry { get; set; }
        public List<string?>? imageIds { get; set; }
        public string? applicant { get; set; }
        public BeneficiaryInfo beneficiaryInfo { get; set; }
    }   

    public class FixedInfo
    {
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Dob { get; set; }
        public string? Nationality { get; set; }
        public string? CountryOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Gender { get; set; }
        public string? Country { get; set; }

        public CompanyInformations? CompanyInfo { get; set; }
        public List<Addresses>? addresses { get; set; }
    }

    public class MetaData
    {
        public string? Key { get; set; }
        public string? Value { get; set; }
    }

    public class ApplicantReviewStatusResponse
    {
        public string? reviewId { get; set; }
        public string? attemptId { get; set; }
        public int attemptCnt { get; set; }
        public int elapsedSincePendingMs { get; set; }
        public string? levelName { get; set; }
        public string? createDate { get; set; }
        public string? reviewDate { get; set; }
        public ReviewResult? reviewResult { get; set; }
        public string? reviewStatus { get; set; }
        public int priority { get; set; }
    }

    public class BeneficiaryInfo
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string country { get; set; }
        public string companyName { get; set; }
        public string registrationNumber { get; set; }
        public string street { get; set; }
        public string buildingNumber { get; set; }
        public string town { get; set; }
        public string state { get; set; }
        public string postCode { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string middleName { get; set; }
        public DateTime? dob { get; set; }
    }



    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    //public class _1005175735
    //{
    //    public string reviewAnswer { get; set; }
    //}

    //public class _10743649
    //{
    //    public string reviewAnswer { get; set; }
    //}

    //public class _1426484419
    //{
    //    public string reviewAnswer { get; set; }
    //}

    //public class _1607250965
    //{
    //    public string reviewAnswer { get; set; }
    //}

    //public class _2022289413
    //{
    //    public string reviewAnswer { get; set; }
    //}

    public class COMPANYBENEFICIARIES
    {
        public ReviewResult reviewResult { get; set; }
        public List<StepStatus> stepStatuses { get; set; }
    }

    public class COMPANYDATA
    {
        public ReviewResult reviewResult { get; set; }
        public List<object> imageIds { get; set; }
    }

    public class COMPANYDOCUMENTS
    {
        public ReviewResult? reviewResult { get; set; }
        public string? idDocType { get; set; }
        public List<int>? imageIds { get; set; }
        public ImageReviewResults? imageReviewResults { get; set; }
        public List<ImageStatus>? imageStatuses { get; set; }
    }

    //public class ImageReviewResults
    //{
    //    [JsonProperty("2022289413")]
    //    public _2022289413 _2022289413 { get; set; }

    //    [JsonProperty("10743649")]
    //    public _10743649 _10743649 { get; set; }

    //    [JsonProperty("1607250965")]
    //    public _1607250965 _1607250965 { get; set; }

    //    [JsonProperty("1426484419")]
    //    public _1426484419 _1426484419 { get; set; }

    //    [JsonProperty("1005175735")]
    //    public _1005175735 _1005175735 { get; set; }
    //}

    public class ImageStatus
    {
        public int imageId { get; set; }
        public string idDocSubType { get; set; }
        public ReviewResult reviewResult { get; set; }
    }

    //public class ReviewResult
    //{
    //    public string reviewAnswer { get; set; }
    //}

    public class Rootd
    {
        public COMPANYDATA? COMPANY_DATA { get; set; }
        public COMPANYDOCUMENTS? COMPANY_DOCUMENTS { get; set; }
        public COMPANYBENEFICIARIES? COMPANY_BENEFICIARIES { get; set; }
    }

    public class StepStatus
    {
        public string name { get; set; }
        public string reviewStatus { get; set; }
        public ReviewResult reviewResult { get; set; }
    }

    public enum BeneficiaryType
    {
        Individual,
        Company
    }
    public class Questionnaires
    {
        public string? Id { get; set; }
        public double? Score { get; set; }
        public List<QuestionnaireSection>? Sections { get; set; } // definition → array
    }

    public class QuestionnaireAnswer
    {
        public string? Id { get; set; }
        public double? Score { get; set; }
        public Dictionary<string, SectionAnswer>? Sections { get; set; }
    }

    public class SectionAnswer
    {
        public double? Score { get; set; }
        public Dictionary<string, QuestionAnswer>? Items { get; set; }
    }
    public class QuestionAnswer
    {
        public string? Value { get; set; }
        public double? Score { get; set; }
        public List<DataScore>? DataScores { get; set; }
    }
    public class DataScore
    {
        public string? Value { get; set; }
        public double? Score { get; set; }
    }
    public class QuestionnaireSection
    {
        public string? id { get; set; }
        public string? Title { get; set; }
        public string? Questionnaire { get; set; }
        public string? Text { get; set; }
        public string? Value { get; set; }
        public List<string>? Values { get; set; }
        public List<string>? items { get; set; }
        public double? Score { get; set; }
    }


    public class QuestionnaireSaveModel
    {
        public string QuestionnaireId { get; set; }
        public double? Score { get; set; }
        public List<QuestionnaireSectionSave> Sections { get; set; } = new();
    }

    public class QuestionnaireSectionSave
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public List<QuestionItemSave> Questions { get; set; } = new();
    }

    public class QuestionItemSave
    {
        public string QuestionId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public double? Score { get; set; }
    }
    public class QuestionnaireItemViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string? Value { get; set; }
    }

    public class QuestionnaireSectionViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public List<QuestionnaireItemViewModel> Items { get; set; } = new();
    }

    public class Check
    {
        public string? answer { get; set; }
        public string? checkType { get; set; }
        public string? createdAt { get; set; }
        public string? id { get; set; }
        public InputDoc? inputDoc { get; set; }
        public PoaCheckInfo? poaCheckInfo { get; set; }
    }

    public class CompanyContact
    {
        public string? type { get; set; }
    }

    public class InputDoc
    {
        public string? idDocType { get; set; }
        public string? country { get; set; }
        public string? firstName { get; set; }
        public string? firstNameEn { get; set; }
        public string? lastName { get; set; }
        public string? lastNameEn { get; set; }
        public string? issuedDate { get; set; }
        public POAAddress? address { get; set; }
    }

    public class PoaCheckInfo
    {
        public string? answer { get; set; }
        public string? unexpired { get; set; }
        public string? acceptableType { get; set; }
        public string? validAddress { get; set; }
        public string? acceptableRegion { get; set; }
        public bool poiAsPoa { get; set; }
        public CompanyContact? companyContact { get; set; }
        public bool unconventionalProvider { get; set; }
    }

    public class POA
    {
        public List<Check>? checks { get; set; }
    }
    public class POAAddress
    {
        public string? street { get; set; }
        public string? state { get; set; }
        public string? buildingNumber { get; set; }
        public string? town { get; set; }
        public string? townEn { get; set; }
        public string? postCode { get; set; }
        public string? country { get; set; }
        public string? flatNumber { get; set; }
        public string? streetEn { get; set; }
        public string? formattedAddress { get; set; }
    }
}
