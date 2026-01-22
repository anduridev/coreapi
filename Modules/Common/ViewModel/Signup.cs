using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class Signup
    {

        [Required(ErrorMessage = "PhoneNo is required")]
        public string? PhoneNo { get; set; }
        [Required(ErrorMessage = "PhoneCode is required")]
        public string? PhoneCode { get; set; }
        public string? Country { get; set; }
        public string? Metadata { get; set; }


        [Required(ErrorMessage = "You must accept the Terms and Conditions")]
        public bool? IsAccepted { get; set; }

        public Guid? ReferralId { get; set; }
        public Guid Id { get; set; }
        public string? Position { get; set; }
        public Guid? PlacementAccId { get; set; }
        public string? PostalCode { get; set; }
        //public string? Town { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "AccountName must have min length of 1 and max Length of 100")]
        public string? AccountName { get; set; }
        public UniversityDetail? UniversityDetails { get; set; }

    }
    public class Personal : Signup
    {
        [StringLength(100, MinimumLength = 1, ErrorMessage = "FirstName must have min length of 1 and max Length of 100")]
        public string? FirstName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "LastName must have min length of 1 and max Length of 100")]
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public DateTime? DOB { get; set; }


    }

    public class Business : Signup
    {
        [StringLength(100, MinimumLength = 1, ErrorMessage = "BusinessName must have min length of 1 and max Length of 100")]
        public string? BusinessName { get; set; }
        public DateTime? IncorporationDate { get; set; }
    }

    public class Verification
    {
        public Guid CustomerId { get; set; }
        public bool? IsPhoneverified { get; set; }
        public bool? IsEmailverified { get; set; }
        public bool? IsKyc { get; set; }
        public bool IsRegister { get; set; }

        public string? modifiedby { get; set; }
    }
    public class VerificationS
    {

        public bool? IsEmail { get; set; }
        public bool? IsPhone { get; set; }
    }


    public class Merchants
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
    }



    public class CustomerNotes
    {
        public Guid? NoteId { get; set; }

    }

    public class ReferenceConfiguration
    {
        public ReferenceBehaviors? ReferenceBehaviors { get; set; }
    }

    public class ReferenceBehaviors
    {
        public string? ReferenceCodeGeneration { get; set; }
    }

    public class UniversityDetail
    {
        public string? ApplicantType { get; set; }
        public string? ProgramType { get; set; }
        public DateTime? IntendedStartDate { get; set; }
        public string? CurrentUniversity { get; set; }
        public string? UniversityOrInstitution { get; set; }
        public string? AdditionalMessage { get; set; }
        public string? DestinationCountry { get; set; }
    }


    public class StudentDocuments
    {
        public Guid? Id { get; set; }
        public List<Documents?> Documents { get; set; }
    }
    public class Documents
    {
        public Guid? Id { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentUrl { get; set; }
    }


    public class ApproveDocuments
    {
        public Guid? Id { get; set; }
        public string? State { get; set; }
    }

}

