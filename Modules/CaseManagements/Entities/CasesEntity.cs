using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class CasesEntity
    {
        public Guid Id { get; set; }
        public string? CaseNumber { get; set; }
        public string? CaseTitle { get; set; }
        public string? CustomerCaseTitle { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? TypeId { get; set; }
        public string? Remarks { get; set; }
        public string? State { get; set; }
        public string? Type { get; set; }
        public bool? IsReqforDoc { get; set; }
        public bool? IsCrypto { get; set; }
        public bool? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public List<CaseAssignaersEntity>? caseAssignaersEntities { get; set; }
        public string? AppName { get; set; }
        public string? Reason { get; set; }

    }
}
