using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Common.ViewModel
{
    public class Address : AddressSummary
    {
        [Required(ErrorMessage = "The Address Line1 field is required.")]
        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        [Required(ErrorMessage = "The City field is required.")]
        public string? City { get; set; }

        [Required(ErrorMessage = "The Postal Code field is required.")]
        public string? PostalCode { get; set; }

        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        //public string? Town { get; set; }
        public string? Metadata { get; set; }
        public string? AddressType { get; set; }
        public bool isTradingAddress { get; set; }

    }

    public class AddressSummary
    {
        public Guid Id { get; set; }

        //[Required(ErrorMessage = "The First Name field is required.")]
        //public string? FirstName { get; set; }

        //[Required(ErrorMessage = "The Last Name field is required.")]
        //public string? LastName { get; set; }

        //public string? FullName { get; set; }

        [Required(ErrorMessage = "The FavoriteName field is required.")]
        public string? FavoriteName { get; set; }

        //[Required(ErrorMessage = "The Email field is required.")]
        //public string? Email { get; set; }

        [Required(ErrorMessage = "The Country field is required.")]
        public string? Country { get; set; }

        [Required(ErrorMessage = "The Province/State field is required.")]
        public string? State { get; set; }

        //public string? PhoneNumber { get; set; }

        //[Required(ErrorMessage = "The Phone Code field is required.")]
        //public string? PhoneCode { get; set; }

        [Required(ErrorMessage = "The Default field is required.")]
        public bool IsDefault { get; set; }
    }
    public class AddressLookUp
    {
        public Guid Id { get; set; }
        public string? FavoriteName { get; set; }
    }
}