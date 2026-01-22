namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class UserProfileEntity
    {
        public Guid Id { get; set; }
        public string? ApplicantId { get; set; }
        public Guid ExternalUserId { get; set; }
        public string? Type { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? Country { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Street { get; set; }
        public string? Gender { get; set; }
        public long? EmergencyContact { get; set; }
        public DateTime? DOB { get; set; }
        public string? EmergencyContactPerson { get; set; }
        public string? PostalCode { get; set; }
    }
}
