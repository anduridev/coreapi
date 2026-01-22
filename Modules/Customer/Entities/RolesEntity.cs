using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class RolesEntity
    {
        public Guid Id { get; set; }
        public string? Role { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public string? Remarks { get; set; }
        public int Status { get; set; }
        public Guid? AppId { get; set; }
        public string? AppName { get; set; }
    }
}
