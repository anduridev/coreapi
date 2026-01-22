using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Entities
{
    public class StatusHistory
    {
        public Guid ID { get; set; }
        public Guid TypeId { get; set; }
        public string? Type { get; set; }
        public string? SubType { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? PayLoad { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public string? FromStatus { get; set; }
        public string? CustomerSubStatus { get; set; }
    }
}
