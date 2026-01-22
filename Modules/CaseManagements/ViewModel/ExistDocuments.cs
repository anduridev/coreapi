using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{
    public class ExistDocuments
    {
    }
    public class CaseAlert //DashboardNotices
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public Guid? TypeId { get; set; }
        public DateTime? Date { get; set; }
        public bool? IsCrypto { get; set; }
        public bool? IsReqforDoc { get; set; }
        public string? Message { get; set; }
    }
}
