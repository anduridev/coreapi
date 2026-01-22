namespace Core.API.Modules.Common.ViewModel
{
    public class UboInfo
    {
        public Guid Id { get; set; }
        public string? UboPosition { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? PhoneNumber { get; set; }
        public string? RecordStatus { get; set; }
        public string? Email { get; set; }
        public string? PhoneCode { get; set; }
        public string? PositionWithCompany { get; set; }
        public string? CompanyName { get; set; }
        public string? RegistrationNumber { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public string? Country { get; set; }
        public string? Note { get; set; }
        public decimal? ShareHolderPercentage { get; set; }
        public UboDocumentDetails? DocDetails { get; set; }

    }

    public class UboDocumentDetails
    {
        public Guid Id { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentFront { get; set; }
        public string? DocumentBack { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? DocExpiryDate { get; set; }
    }
}
