using Microsoft.PowerBI.Api.Models;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PbiReportModel
    {
        public Guid id { get; set; }
        public string? Type { get; set; }
        public string? TokenType { get; set; } 
        public EmbedToken? accessToken { get; set; }
        public string? embedUrl { get; set; }
        public string? WebUrl { get; set; }
        public string? permissions { get; set; }
    }
    public class ReportDetails
    {
        public int RecOrder { get; set; }
        public string? Name { get; set; }
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string? Description { get; set; }
        public string? ReportPath { get; set; }
        public string? ThumbNail { get; set; }
        public string? PathType { get; set; }
        public string? Type { get; set; }
        public bool Isadmin { get; set; }
    }
}