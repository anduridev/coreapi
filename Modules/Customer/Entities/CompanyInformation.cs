namespace Core.API.Modules.Customer.Entities
{
    public class CompanyInformation
    {
            public Guid Id { get; set; }
            public string? ApplicantId { get; set; }
            public Guid UserProfileId { get; set; }
            public string? Name { get; set; }
            public string? RegistrationNumber { get; set; }
            public string? Country { get; set; }
            public string? Address { get; set; }
            public string? Type { get; set; }
            public string? Email { get; set; }
            public string? PhoneNo { get; set; }
            public string? TaxId { get; set; }
            public string? RegistrationLocation { get; set; }
            public string? Website { get; set; }
            public string? PostalAddress { get; set; }
            public DateTime CreatedDate { get; set; }
            public string? FirstName { get; set; }
            public string? MiddleName { get; set; }
            public string? LastName { get; set; }
            public string? Gender { get; set; }
            public string? Nationality { get; set; }
            public string? FlatNumber { get; set; }
            public string? Street { get; set; }
            public string? State { get; set; }
            public string? BuildingNumber { get; set; }
            public string? Town { get; set; }
            public string? PostCode { get; set; }
            public DateTime? DateofIncorporation { get; set; }

            public bool? IsDefault { get; set; }
            public string? Line2 { get; set; }
            public string? Provider { get; set; }
            public virtual List<CompanyBeneficiaries>? CompanyBeneficiaries { get; set; }
            public virtual UserProfileEntity? UserProfile { get; set; }
    }
}
