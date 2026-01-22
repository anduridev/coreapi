using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Kyc.ViewModel
{
    public class KycStateUpdate
    {
        [StringLength(100, MinimumLength = 1, ErrorMessage = "KycState must have min length of 1 and max Length of 100")]
        public string? KycState { get; set; }
        public string? Remarks { get; set; }
        public string? Metadata { get; set; }
    }
    public class CustomerKycCardCreationModel
    {
        public Guid CustomerId { get; set; }
    }
}
