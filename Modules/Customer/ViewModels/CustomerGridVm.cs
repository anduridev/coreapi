using System.Collections.Generic;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class Customer //NeoCustomerVM
    {
        public Guid Id { get; set; }
        public string? CustomerId { get; set; }
        public string? BusinessORPersonalName { get; set; }
        public string? UserName { get; set; }
        public string? Country { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? PhoneVerified { get; set; }
        public string? EmailVerIfied { get; set; }
        public string? KYCORKYBVerified { get; set; }
        public string? AccountType { get; set; }
        public string? Reference { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? State { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ReasonForRejection { get; set; }
        public string? commissionTier { get; set; }
        public string? Role { get; set; }
        public string? AMLStatus { get; set; }
        public string? CustomerSubStatus { get; set; }
        public string? WalletAddress { get; set; }
        public string? ReKyc { get; set; }
        public string? PooledAccount { get; set; }
        public string? PaymentStatus { get; set; }
        public string? DocumentState { get; set; }
    }

   
}
