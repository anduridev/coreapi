using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Common.ViewModel
{
    public class AMLStatusSummary
    {
        [Required]
        public Guid TypeId { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "AMLStatus must have min length of 1 and max Length of 50")]
        public string? AMLStatus { get; set; }
        [Required]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Type must have min length of 1 and max Length of 200")]
        public string? Type { get; set; }
        public string? AMLRemarks { get; set; }
    }
}
