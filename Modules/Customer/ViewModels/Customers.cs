using System.Collections.Generic;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class Customers
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? FavoriteName { get; set; }
        public string? Email { get; set; }
        public DateTime? DOB { get; set; }
        public string? BusinessName { get; set; }
        public string? Reference { get; set; }
        public bool? IsEmialVerified { get; set; }
        public string? RefferalCode { get; set; }
        public string? Role { get; set; }
        public string? Phonecode { get; set; }
        public string? PhoneNo { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? ProfilePic { get; set; }
        public string? Currency { get; set; }
        public string? ReferralCode { get; set; }
        public string? CustomerState { get; set; }
        public int? IsCustomerUpdated { get; set; }
        public bool? IsReferralRequired { get; set; }
        public bool? IsReferralMandatory { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UserCreated { get; set; }
        public int? Status { get; set; }
        public bool? IsCheck { get; set; }
        public string? Position { get; set; }

    }

}
