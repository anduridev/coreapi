using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel
{

    public class DocRepository
    {
        public Guid? Id { get; set; }
        public string? FileName { get; set; }
        public string? State { get; set; }
        public long? FileSize { get; set; }

    }

    public class UserMessage
    {
        public Guid Id { get; set; }
        public Guid DocunetDetailId { get; set; }
        public Guid CaseId { get; set; }
        public string? Path { get; set; }
       // [Required (ErrorMessage = "Message is required")]
        public string? Reply { get; set; }
        public string? Status { get; set; }
        public string? RepliedBy { get; set; }
        public DateTime RepliedDate { get; set; }
        public bool IsCustomer { get; set; }
        public string? Metadata { get; set; }
        public List<DocRepository>? repositories { get; set; }
    }
}
