using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PayeeState
    {
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Status must have min length of 1 and max length of 100")]
        public string? Status { get; set; }
        public string? ModifiedBy { get; set; }
        public string? RejectReason { get; set; }
        public string? Metadata { get; set; }
    }
}
