namespace Core.API.Modules.Kyc.ViewModel
{
 
    public class Address
    {
        public string? street { get; set; }
        public string? state { get; set; }
        public string? buildingNumber { get; set; }
        public string? town { get; set; }
        public string? postCode { get; set; }
        public string? country { get; set; }
        public string? flatNumber { get; set; }
        public string? subStreet { get; set; }
    }

    public class Agreement
    {
        public List<Item> items { get; set; }
        public string createdAt { get; set; }
        public string acceptedAt { get; set; }
        public string source { get; set; }
        public List<string> recordIds { get; set; }
    }

    public class Beneficiarys
    {
        public string id { get; set; }
        public string applicantId { get; set; }
        public List<string> types { get; set; }
        public bool submitted { get; set; }
        public BeneficiaryInfo beneficiaryInfo { get; set; }
        public FixedInfo fixedInfo { get; set; }

    }

    public class BeneficiarysInfo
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
        public string dob { get; set; }
    }

    public class CompanyData
    {
        public bool enabled { get; set; }
        public string levelName { get; set; }
        public List<Field> fields { get; set; }
        public object customFields { get; set; }
    }

    public class CompanyBeneficiaryDefinition
    {
        public string category { get; set; }
        public Individual individual { get; set; }
        public Company company { get; set; }
    }

    public class CompanyDocsGroupDefinition
    {
        public string label { get; set; }
        public List<string> subTypes { get; set; }
        public bool required { get; set; }
    }

    public class CompanyInfo
    {
        public string companyName { get; set; }
        public string registrationNumber { get; set; }
        public string country { get; set; }
        public Address address { get; set; }
        public int ownershipStructureDepth { get; set; }
        public List<Beneficiarys> beneficiaries { get; set; }
    }

    public class DocSet
    {
        public string idDocSetType { get; set; }
        public List<Field> fields { get; set; }
        public List<CompanyDocsGroupDefinition> companyDocsGroupDefinitions { get; set; }
        public List<CompanyBeneficiaryDefinition> companyBeneficiaryDefinitions { get; set; }
    }

    public class Field
    {
        public string name { get; set; }
        public bool required { get; set; }
        public bool prefill { get; set; }
        public object immutableIfPresent { get; set; }
    }

    public class CompanyFixedInfo
    {
        public CompanyInfo companyInfo { get; set; }
    }

    public class CompanyIdDoc
    {
        public string idDocType { get; set; }
        public string country { get; set; }
    }

    public class Individual
    {
        public bool enabled { get; set; }
        public string levelName { get; set; }
        public List<Field> fields { get; set; }
        public object customFields { get; set; }
    }

    public class CompanysInfo
    {
        public List<IdDoc> idDocs { get; set; }
    }

    public class Item
    {
        public string id { get; set; }
        public string acceptedAt { get; set; }
        public string source { get; set; }
        public string type { get; set; }
        public List<string> recordIds { get; set; }
    }

    public class KybSettings
    {
        public double shareholderThreshold { get; set; }
        public double uboThreshold { get; set; }
        public object disableCompanySearchAndPrefill { get; set; }
    }

    public class RequiredIdDocs
    {
        public List<string> includedCountries { get; set; }
        public List<DocSet> docSets { get; set; }
        public KybSettings kybSettings { get; set; }
    }

    public class Review
    {
        public string reviewId { get; set; }
        public string attemptId { get; set; }
        public int attemptCnt { get; set; }
        public int elapsedSincePendingMs { get; set; }
        public int elapsedSinceQueuedMs { get; set; }
        public bool reprocessing { get; set; }
        public string levelName { get; set; }
        public object levelAutoCheckMode { get; set; }
        public string createDate { get; set; }
        public string reviewDate { get; set; }
        public ReviewResult reviewResult { get; set; }
        public string reviewStatus { get; set; }
        public int priority { get; set; }
    }

    public class CompanyReviewResult
    {
        public string reviewAnswer { get; set; }
        public List<string> rejectLabels { get; set; }
    }

    public class RootB
    {
        public string id { get; set; }
        public string createdAt { get; set; }
        public string key { get; set; }
        public string clientId { get; set; }
        public string inspectionId { get; set; }
        public string externalUserId { get; set; }
        public string sourceKey { get; set; }
        public Info info { get; set; }
        public FixedInfo fixedInfo { get; set; }
        public string email { get; set; }
        public string applicantPlatform { get; set; }
        public string ipCountry { get; set; }
        public Agreement agreement { get; set; }
        public RequiredIdDocs requiredIdDocs { get; set; }
        public Review review { get; set; }
        public string lang { get; set; }
        public string type { get; set; }
        public List<object> notes { get; set; }
    }


    public class BeneficiariesData
    {
        public string id { get; set; }
        public string createdAt { get; set; }
        public string email { get; set; }
        public string type { get; set; }
        public string inspectionId { get; set; }
        public FixedInfo fixedInfo { get; set; }
        // public List<string> memberOf { get; set; }

    }


}
