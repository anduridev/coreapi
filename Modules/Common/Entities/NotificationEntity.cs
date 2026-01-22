namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class NotificationEntity
    {
        public Guid? Id { get; set; }
        public Guid? CustomerId { get; set; }
        public DateTime? NotifiedDate { get; set; }
        public string? Action { get; set; }
        public string? Message { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? ReadDate { get; set; }
        public string? App { get; set; }
        public string? NotificationType { get; set; }
    }
}
