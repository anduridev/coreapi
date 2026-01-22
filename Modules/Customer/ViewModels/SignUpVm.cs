using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Customer.ViewModels
{
    public class SignUpVm
    {
        public Guid Id { get; set; }
        [Required]
        public Guid UserId { get; set; }
        [Required(ErrorMessage = "User name required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "UserName must have min length of 1 and max Length of 50")]
        public string? UserName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "FirstName must have min length of 1 and max Length of 100")]
        public string? FirstName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "LastName must have min length of 1 and max Length of 100")]
        public string? LastName { get; set; }
        public bool IsEmialVerified { get; set; }
        public string? Isbusines { get; set; }
        [Required(ErrorMessage = "PhoneNo is required")]
        public string? PhoneNo { get; set; }
        [Required(ErrorMessage = "PhoneCode is required")]
        public string? PhoneCode { get; set; }
        public string? Country { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,100}$", ErrorMessage = "Invalid email address")]
        [StringLength(50, ErrorMessage = "Invalid email address", MinimumLength = 6)]
        public string? Email { get; set; }
        public string? BusinessName { get; set; }
        public Guid? AccountManager { get; set; }
        public bool IsAdmin { get; set; }

        public string? ReferralCode { get; set; }
        public string? Info { get; set; }

        public bool? IsCustomerUpdated { get; set; }


        public string? AddressLine1 { get; set; }
        //public string? Town { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Gender { get; set; }
        public string? AccountType { get; set; }
        public DateTime? IncorporationDate { get; set; }
        public DateTime? Dob { get; set; }
        public string? Position { get; set; }
        public Guid? PlacementAccId { get; set; }

    }
    public class VerificationVm
    {
        public Guid CustomerId { get; set; }
        public bool? IsPhoneverified { get; set; }
        public bool? IsEmailverified { get; set; }
        public bool? IsKyc { get; set; }
        public string? modifiedby { get; set; }
        public bool IsRegister { get; set; }
        public SaveProductModel? SaveProductModel { get; set; }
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
}
