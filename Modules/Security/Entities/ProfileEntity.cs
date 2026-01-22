namespace NeoBankContainers.Services.Core.API.Security.Entities
{
    public class ProfileEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Gender { get; set; }
        public DateTime? Dob { get; set; }
        public string? IdIssuranceCountry { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? FrontIdPhoto { get; set; }
        public string? HandHoldingPhoto { get; set; }
        public string? EmergencyContact { get; set; }
        public virtual CustomerEntity? Customer { get; set; }
    }
}
