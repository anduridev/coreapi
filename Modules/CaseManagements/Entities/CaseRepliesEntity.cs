using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class CaseRepliesEntity
    {
        public Guid Id { get; set; }
        public Guid DocumentDetailId { get; set; }
        public string? Path { get; set; }
        public string? Reply { get; set; }
        public string? RepliedBy { get; set; }
        public DateTime RepliedDate { get; set; }
        public bool IsCustomer { get; set; }
        public string? Documents { get; set; }
    }
}
