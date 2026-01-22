using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Common.ViewModel
{
    public class EnableDisable
    {
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Status must have min length of 1 and max length of 100")]
        public string? Status { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
