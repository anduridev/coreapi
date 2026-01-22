using System.ComponentModel.DataAnnotations;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{
    public class Template //CaseTemplate
    {
        public Guid Id { get; set; }
        [Required]
        public string? TemplateName { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [Required]
        [StringLength(1000, MinimumLength = 1, ErrorMessage = "Remarks must have min length of 1 and max Length of 500")]
        public string? Remarks { get; set; }
        public string? Metadata { get; set; }
    }

}
