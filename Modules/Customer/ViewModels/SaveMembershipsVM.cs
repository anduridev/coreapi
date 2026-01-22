using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Customer.ViewModels
{
    public class SaveMembershipsVM
    {
        public Guid Id { get; set; }
        [StringLength(50, ErrorMessage = "AccountName cannot exceed 50 characters.")]
        [Required(ErrorMessage = "AccountName is required")]
        public string? Name { get; set; }
        public Guid? AccountId { get; set; }
        public Guid? PlacementAccId { get; set; }
        public string? Position { get; set; }
        [StringLength(100, ErrorMessage = "FirstName cannot exceed 100 characters.")]
        public string? FirstName { get; set; }
        [StringLength(100, ErrorMessage = "LastName cannot exceed 100 characters.")]
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        [StringLength(50, ErrorMessage = "UserName cannot exceed 50 characters.")]
        public string? UserName { get; set; }
        public DateTime? DOB { get; set; }
        public string? CountryOfResidence { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNumber { get; set; }
        public bool? IsShopper { get; set; }
        public string? Txhash { get; set; }
        public SaveProductModel? SaveProductModel { get; set; }
    }

    public class SaveProductModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Payment method is required.")]
        public string? PaymentMethod { get; set; }
        public Guid? WalletId { get; set; }
        public string? Network { get; set; }
        public string? Coin { get; set; }
        public List<Guid>? Coupons { get; set; }
        public Guid? ShippingAddressId { get; set; }
        [Required(ErrorMessage = "Package Id is required.")]
        public Guid PackageId { get; set; }
        public decimal? TokenAmount { get; set; }
        public decimal? RemainingAmount { get; set; }
        public decimal? TokenPrice { get; set; }
        public Dictionary<Guid, int>? ProductIds { get; set; }
    }

    public class RegisterMembershipVM
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? RefferalId { get; set; }
        public string? Position { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public string? UserName { get; set; }
        public DateTime? DOB { get; set; }
        public string? CountryOfResidence { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNumber { get; set; }
        public SaveProductModel? SaveProductModel { get; set; }
    }

    public class UserRoleVm
    {
        public string? Email { get; set; }
        public string? UserId { get; set; }
        public Guid Id { get; set; }
    }
    public class MembershipLuModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? State { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class ReferralMemberDetails
    {
        public Guid CustomerId { get; set; }
        public string? Name { get; set; }
        public bool IsBusiness { get; set; }

    }
    public class CustomerReferralsVm
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime? CreatedDate { get; set; }
    }



    public class VirtualMlmCardProgram
    {
        public string? type { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? CryptoWalletId { get; set; }
        public KycData? KycData { get; set; }

    }

    public class KycData
    {

        public bool? KycRequiredWhileApplyCard { get; set; }
        public string? AdditionaldocForActiveCard { get; set; }
        public string? Requirement { get; set; }
        public KycFullName? FullName { get; set; }
        public KycBasic? Basic { get; set; }
        public Kycpfc? PFC { get; set; }
        public Kycpb? PB { get; set; }
        public Kycpphs? PPHS { get; set; }

    }


    public class KycFullName
    {
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
    }

    public class KycBasic
    {
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? PhoneNo { get; set; }
        public string? PhoneCode { get; set; }
        public string? Country { get; set; }
        public string? DOB { get; set; }

        public string? City { get; set; }
        public string? Gender { get; set; }
    }

    public class Kycpfc
    {
        public string? DocType { get; set; }
        public string? DocId { get; set; }
        public string? DocExpiryDate { get; set; }
        public string? FrontDoc { get; set; }
        public string? BackDoc { get; set; }
        public string? MixDoc { get; set; }
    }



    public class Kycpb    
    {

        public string? BiomatricDoc { get; set; }

        public string? DocId { get; set; }

    }

    public class Kycpphs
    {


        public string? HandHoldingIDPhoto { get; set; }
        public string? SignImage { get; set; }
        public string? FaceImage { get; set; } 
    }

    public class KycAddress
    {
        public Guid? AddressId { get; set; }
    }
    public class SponsorDetail
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }
}