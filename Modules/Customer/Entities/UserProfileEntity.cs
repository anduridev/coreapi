namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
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
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public string? UserData { get; set; }
        public string? PoaDetails { get; set; }
        public string? CompanyCheckDetails { get; set; }
        public string? PostalCode { get; set; }

        public string? Gender { get; set; }

        public string? FullName { get; set; }

        public DateTime? DocExpireDate { get; set; }

        public string? DocumentNumber { get; set; }

        public string? IdIssuingCountry { get; set; }
        public string? Provider { get; set; }
     
        public virtual ICollection<CustomerIdTypesEntity>? CustomerIdTypes { get; set; }
    }
}
