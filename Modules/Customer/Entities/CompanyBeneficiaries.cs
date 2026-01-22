namespace Core.API.Modules.Customer.Entities
{
    public class CompanyBeneficiaries
    {
            public Guid Id { get; set; }
            public Guid CompanyInfoId { get; set; }
            public string? ApplicantId { get; set; }
            public string? Email { get; set; }
            public string? FirstName { get; set; }
            public string? MiddleName { get; set; }
            public string? LastName { get; set; }
            public DateTime? Dob { get; set; }
            public string? Nationality { get; set; }
            public string? CountryOfBirth { get; set; }
            public string? PhoneNo { get; set; }
            public string? Street { get; set; }
            public string? State { get; set; }
            public string? BuildingNumber { get; set; }
            public string? Town { get; set; }
            public string? PostCode { get; set; }
            public string? Country { get; set; }
            public string? Type { get; set; }
            public int TotalFilesCount { get; set; }
            public DateTime CreatedDate { get; set; }

            public string? SubType { get; set; }
            public string? PhoneCode { get; set; }
            public string? BeneficairyType { get; set; }
            public string? CompanyName { get; set; }
            public string? RegistrationNumber { get; set; }
            public string? Remarks { get; set; }
            public decimal? ShareHolderPercentage { get; set; }
            public virtual CompanyInformation? CompanyInformation { get; set; }
    }
}
