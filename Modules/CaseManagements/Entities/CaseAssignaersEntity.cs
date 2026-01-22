using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class CaseAssignaersEntity
    {
        public Guid Id { get; set; }
        public string? Type { get; set; }
        public Guid? TypeId { get; set; }
        public string? UserId { get; set; }
        public string? AssignedRemarks { get; set; }
        public string? CaseSubState { get; set; }
        public DateTime? CreatedDate { get; set; }
        public virtual CasesEntity? CasesEntity { get; set; }    
    }
}
