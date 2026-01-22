namespace NeoBankContainers.Services.Core.API.Security.Entities
{
    public class RolePermissionEntity
    {
        public Guid Id { get; set; }
        public Guid? RoleId { get; set; }
        public string? AppName { get; set; }
        public string? FeatureName { get; set; }
        public string? ScreenName { get; set; }
        public bool IsEnabled { get; set; }
        public string? Permissions { get; set; }
        public string? Permissionkey { get; set; }
        public int Status { get; set; }
        public int RecOrder { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public Guid? ParentId { get; set; }
        public string? Path { get; set; }
        public bool? IsAnalytics { get; set; }
        public string? ClassName { get; set; }
        public bool? IsEnableHelpLink { get; set; }
        public string? HelpLinkURL { get; set; }
    }

}
