namespace NeoBankContainers.Services.Core.API.Modules.Security.ViewModels
{
    public class MenuLinksViewModel
    {
        public Guid? Id { get; set; }
        public string? FeatureName { get; set; }
        public string? ScreenName { get; set; }
        public string? Permissionkey { get; set; }
        public bool? IsEnabled { get; set; }
        public string? ClassName { get; set; }
        public string? Icon { get; set; }
        public string? Path { get; set; }
        public Guid? ParentId { get; set; }
        public bool? IsAnalytics { get; set; }
        public bool? IsHelpLink { get; set; }
        public string? HelpLink { get; set; }
    }

}