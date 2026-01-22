namespace NeoBankContainers.Services.Core.API.Modules.Security.ViewModels
{
    public class Permissions
    {
        public List<Action>? Actions { get; set; }
        public List<Tab>? Tabs { get; set; }
    }
    public class Action
    {
        public string? Name { get; set; }
        public bool IsEnabled { get; set; }
        public string? Icon { get; set; }
    }
    public class Tab
    {
        public string? Name { get; set; }
        public bool IsEnabled { get; set; }
        public string? Icon { get; set; }
        public List<Action>? Actions { get; set; }
    }
}
