using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{
    public class CaseResponse
    {
        public Guid Id { get; set; }
        public string? Number { get; set; }
        public string? Title { get; set; }
        public string? CustomerCaseTitle { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Remarks { get; set; }
        public string? State { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public bool? Status { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
    }
    public class Case
    {
        [Required]
        public Guid Id { get; set; }
        [StringLength(80, MinimumLength = 1, ErrorMessage = "CaseNumber must have min length of 1 and max Length of 80")]
        public string? Number { get; set; }
        [StringLength(200, MinimumLength = 1, ErrorMessage = "CaseTitle must have min length of 1 and max Length of 200")]
        public string? Title { get; set; }
        public string? AppName { get; set; }
        public List<AssignedTo>? AssignedTo { get; set; }
        public IDictionary<string, string>? CommonModel { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Remarks { get; set; }
        [StringLength(80, MinimumLength = 1, ErrorMessage = "State must have min length of 1 and max Length of 80")]
        public string? State { get; set; }
        public DateTime? CreatedDate { get; set; }
        [StringLength(200, ErrorMessage = "CreatedBy must have min length of 1 and max Length of 200")]
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [StringLength(200, ErrorMessage = "ModifiedBy must have min length of 1 and max Length of 200")]
        public string? ModifiedBy { get; set; }
        public bool Status { get; set; }
        public List<CaseDetailsModel>? Details { get; set; }
        public string? DocumentNames { get; set; }
        [StringLength(200, ErrorMessage = "Customer Case Title length maximum  200 charcters")]
        public string? CustomerCaseTitle { get; set; }

        public bool? IsCustomerDocument { get; set; }
        public bool? IsCrypto { get; set; }
        public Guid? TypeId { get; set; }
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Type must have min length of 1 and max Length of 200")]
        public string? Type { get; set; }
        public List<string>? StateLu { get; set; }
        public List<string>? SubStateLu { get; set; }
        public List<ExistDocuments>? documentDetails { get; set; }
        public bool? IsReqforDoc { get; set; }
        public string? Reason { get; set; }
        public string? Metadata { get; set; }

    }
    public class CaseIds
    {
        public string? CaseId { get; set; }
        public string? CaseNumber { get; set; }
    }
    public class AssignedTo
    {
        public Guid Id { get; set; }
        [StringLength(8000, MinimumLength = 1, ErrorMessage = "AssignedToIds must have min length of 1 and max Length of 8000")]
        [Required]
        public string? AssignedToIds { get; set; }
        public string? AssignedRemarks { get; set; }
        [StringLength(500, ErrorMessage = "Case SubState length maximum 500 charcters")]
        public string? CaseSubState { get; set; }
        public string? RecordStatus { get; set; }
        public DateTime? CreatedDate { get; set; }

    }

    public class CaseSummary
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? Number { get; set; } //CaseNumber
        public string? Title { get; set; } //CaseTitle
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public bool? Status { get; set; }
        public string? State { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
    }
}
