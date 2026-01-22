using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Entities
{
    public class TeamInvitesEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNo { get; set; }
        public string? MembershipType { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? MemberId { get; set; }
    }
}
