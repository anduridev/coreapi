namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class AuditLogEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime? Date { get; set; }
        public string? Product { get; set; }
        public string? Action { get; set; }
        public Guid? TypeId { get; set; }
        public string? State { get; set; }
        public string? CountryName { get; set; }
        public string? IpAddress { get; set; }
        public string? ActionState { get; set; }
        public string? Info { get; set; }
        public string? DeviceInfo { get; set; }
        public string? Description { get; set; }
        public string? SystemError { get; set; }
        public bool? IsUserAction { get; set; }
        public int? RetryCount { get; set; }
    }
}
