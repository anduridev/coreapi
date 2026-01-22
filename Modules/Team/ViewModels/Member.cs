using Yellowblock.Utils;
using System;
using System.Text.Json.Serialization;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ViewModels
{
    public class Member : Invite
    {
        public Guid Id { get; set; }
        public string? RefId { get; set; }
        public DateTime? RegisteredDate { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RecordStatus Status { get; set; }
        public string? CustomerState { get; set; }
        public string? FullName { get; set; }
        public string? Image { get; set; }
        public string? BusinessName { get; set; }
        public string? AccountType { get; set; }
        public string? Country { get; set; }
        public DateTime? IncorporationDate { get; set; }
    }
    public class TeamsInvitesGridVM
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class ReferralResponse
    {
        public Guid Id { get; set; }
        public string? CustomerId { get; set; }
        public DateTime? Date { get; set; }
        public RecordStatus Status { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNo { get; set; }
        public string? PhoneCode { get; set; }
    }
}
