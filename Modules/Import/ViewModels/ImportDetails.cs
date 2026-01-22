using System;

namespace NeoBankContainers.Services.Core.API.Modules.Import.ViewModels
{
    public class ImportDetails   
    {
        public Guid Id { get; set; }
        public string? FilePath { get; set; }
        public int? TotalCount { get; set; }
        public int? FailedCount { get; set; }
        public string? UploadedBy { get; set; }
        public string? State { get; set; }
        public string? Type { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}
