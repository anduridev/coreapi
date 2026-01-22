using System;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{
    public class DocRepositoryVM
    {
        public Guid Id { get; set; }
        public string? ScreenName { get; set; }
        public string? TableName { get; set; }
        public string? FieldName { get; set; }
        public string? Url { get; set; }
        public string? FileName { get; set; }
        public string? BlobFileName { get; set; }
        public Guid? DocTypeId { get; set; }
        public bool? Status { get; set; }
        public string? State { get; set; }
        public string? DocType { get; set; }
        public string? Remarks { get; set; }
        public string? DocumentName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CustomerId { get; set; }
    }
}
