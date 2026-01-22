using System;

namespace NeoBankContainers.Services.Core.API.Modules.Import.Entities
{
    public class ImportEntities
    {
        public Guid Id { get; set; } 
        public string? FilePath { get; set; } 
        public string? FileName { get; set; }
        public int? TotalCount { get; set; } 
        public int? FailedCount { get; set; }
        public string? State { get; set; } 
        public string? Remarks { get; set; } 
        public string? CreatedBy { get; set; } 
        public DateTime? CreatedDate { get; set; } 
        public string? Type { get; set; } 
        
    }
}
