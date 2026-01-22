using NeoBankContainers.Services.Core.API.Modules.Security.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Security.ViewModels
{
    public class RoleSaveModel
    {
        public Guid Id { get; set; }
        //[Required]
        //[StringLength(40, MinimumLength = 1, ErrorMessage = "RoleName must have min length of 1 and max Length of 40")]
        public string? RoleName { get; set; }
        public Guid? AppId { get; set; }
        public string? AppName { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsAnalytics { get; set; }
        public List<FeaturesModel> features { get; set; }

    }
    public class FeaturesModel
    {
        public Guid Id { get; set; }
        public string FeatureName { get; set; }
        public string ScreenName { get; set; }
        public bool IsEnabled { get; set; }
        public string Permissionkey { get; set; }
        public string RecStatus { get; set; }
        public int RecOrder { get; set; }
        public Permissions Permissions { get; set; }
    }

    public class ParentIdsModel
    {
        public Guid Id { get; set; }
        public string? FeatureName { get; set; }
    }
}
