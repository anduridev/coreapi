using System.ComponentModel.DataAnnotations;
using Yellowblock.Utils;

namespace Core.API.Modules.Memberships.ViewModel
{
    public class MembershipSummary
    {
        public Guid Id { get; set; } 
        public string? Name { get; set; } 
        public decimal? Price { get; set; } 
        //public decimal? ReferralBonus { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public bool? IsDefault { get; set; }
        public string? Status { get; set; }
        public bool? IsFeeSetupCompleted { get; set; }
        public string? AccountType { get; set; }
        public int? RecOrder { get; set; }
    }
    public class Membership 
    {
        public Guid? Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Name must have min length of 1 and max Length of 50")]
        public string? Name { get; set; }
        [Required]
        public decimal? Price { get; set; }
        //[Required]
        //public decimal? ReferralBonus { get; set; }


        [Required]
        public string? AccountType { get; set; }
        public string? Metadata { get; set; }
    }



}
