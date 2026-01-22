using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class CaseNotificationsEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? DocumentId { get; set; }
        public string? Status { get; set; }
        public bool? IsShow { get; set; }
        public DateTime? Date { get; set; }

    }
}
