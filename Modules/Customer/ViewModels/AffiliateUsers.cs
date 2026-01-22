using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class AffiliateUsers
    {
        public Guid? CustomerId { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? Country { get; set; }
        public string? Email { get; set; }
        public string? ReferenceId { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
