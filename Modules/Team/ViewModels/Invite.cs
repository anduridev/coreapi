using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ViewModels
{
    public class Invite
    {

        public string? MemberId { get; set; }
        public string? FirstName { get; set; }
        public string? UserName { get; set; }
        public string? LastName { get; set; }
        public string? Country { get; set; }
        public string? Gender { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? PhoneCode { get; set; }
        public string? KycState
        {
            get; set;
        }
        public string? KycRemarks { get; set; }
        public string? PaymentStatus { get; set; }
        public string? DocumentState { get; set; }
        public DateTime? InvitedDate { get; set; }
    }
    public class PassHash
    {

        public string? Hash { get; set; }
        public string? password { get; set; }

    }

    public class CreatePaymentIntentRequest
    {
        public long Amount { get; set; }
        public string Currency { get; set; } = "usd";
    }
    public class CreatePaymentIntentResponse
    {
        public string PaymentIntentId { get; set; }
        public string ClientSecret { get; set; }
        public string Status { get; set; }
        public long Amount { get; set; }
        public string Currency { get; set; }
    }
    public class StudentPaymentStateChange
    {
        public Guid? Id { get; set; }
        public string? State { get; set; }
        public string? Remakrs { get; set; }
        public string? ModifiedDate { get; set; }
    }
}

