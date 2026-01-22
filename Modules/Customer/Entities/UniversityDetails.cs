using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace Core.API.Modules.Customer.Entities
{
    public class UniversityDetails
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? ApplicantType { get; set; }
        public string? CurrentUniversity { get; set; }
        public DateTime? IntendedStartDate { get; set; }
        public string? UniversityOrInstitution { get; set; }
        public string? ProgramType { get; set; }
        public string? AdditionalMessage { get; set; }
        public string? Documents { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? DestinationCountry { get; set; }
       
    }
}
