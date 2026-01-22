using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Security.ViewModels
{
    public class Role
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(40, MinimumLength = 1, ErrorMessage = "RoleName must have min length of 1 and max Length of 40")]
        public string? RoleName { get; set; }
        public Guid? AppId { get; set; }
        public string? AppName { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public List<FeatureModel>? features { get; set; }
    }
    public class FeatureModel
    {
        public Guid Id { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "FeatureName must have min length of 1 and max length of 100")]
        public string? FeatureName { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "ScreenName must have min length of 1 and max length of 100")]
        public string? ScreenName { get; set; }
        public bool IsEnabled { get; set; }
        public string? Permissionkey { get; set; }
        public string? RecStatus { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "RecOrder must have min length of 1 and max length of 100")]
        public int RecOrder { get; set; }
        public Permissions? Permissions { get; set; }
    }

}
