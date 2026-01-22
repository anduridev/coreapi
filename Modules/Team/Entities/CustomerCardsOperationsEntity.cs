using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Entities
{
    public class CustomerCardsOperationsEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? DocId { get; set; }
        public string? CardId { get; set; }
        public string? RequestNumber { get; set; }
        public string? RequestedStatus { get; set; }
        public string? Remarks { get; set; }
        public string? ResponseStatus { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
