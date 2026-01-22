namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class Customer
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Email { get; set; }

    }

    public class Profile
    {
        public Guid? Id { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneCode { get; set; }
        public string? Country { get; set; }
        public string? Reference { get; set; }
        public string? AccountType { get; set; }
        public string? Logo { get; set; }
        public string? Gender { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Line1 { get; set; }
        public string? PostalCode { get; set; }


    }

    public class PersonalProfile : Profile
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public DateTime? DOB { get; set; }
    }

    public class BusinessProfile : Profile
    {

        public string? BusinessName { get; set; }
        public DateTime? IncorporationDate { get; set; }
        public string? ReferralLogo { get; set; }
        public string? UserName { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Line1 { get; set; }
        public string? PostalCode { get; set; }
    }


    public class AdminProfile : PersonalProfile
    {
        public string? Image { get; set; }
        public string? State { get; set; }
        public string? Gender { get; set; }
        public string? KycStatus { get; set; }
        public string? ReferralCode { get; set; }
        public decimal? ReferralCommission { get; set; }
        public string? CustomerReferralFullName { get; set; }
        public bool? IsPoliticallyExposed { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? PooledAccount { get; set; }
        public string? ReferralLink { get; set; }
        public bool? IsShowReferral { get; set; }
    }
    public class AddressInfoVM
    {
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? Mobilenumber { get; set; }
        public string? Country { get; set; }
    }
}
