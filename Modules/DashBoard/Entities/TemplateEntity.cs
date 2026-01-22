using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class TemplateEntity
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Subject { get; set; }
        public string? TemplateContent { get; set; }
        public int Status { get; set; }
        public string? Type { get; set; }
        public string? AppName { get; set; }
        public string? ScreenName { get; set; }
    }
}
