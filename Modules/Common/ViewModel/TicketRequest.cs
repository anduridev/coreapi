namespace Core.API.Modules.Common.ViewModel
{
    public class TicketRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public List<AttachmentViewModel> Attachments { get; set; } = new();
    }
    public class AttachmentViewModel
    {
        public long Id { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string url { get; set; }
    }
    public class ReplyRequest
    {
        public string Message { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<AttachmentViewModel> Attachments { get; set; } = new();
    }
    public class TicketSummary
    {
        public long Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class ZendeskAttachmentDto
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public string FileBase64 { get; set; }
    }
}
