using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class ReferralCodeModel
    {
        public bool? IsValidReferral { get; set; }
        public string? CustomerName { get; set; }
    }


    public class Referrals
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? Username { get; set; }
        public string? PhoneNo { get; set; }
        public string? CustomerId { get; set; }
        public string? Email { get; set; }
        public DateTime? Date { get; set; } // joindate
        public string? PhoneCode{ get; set; }
    }


    public class ReferralUpdate
    {
        public string? ReferralCode { get; set; }
        public int? IsCustomerUpdated { get; set; }
    }


    public class CustomerReferralUpdate
    {
        public string? ReferralCode { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
