namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class AuditLogs
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public DateTime? Date { get; set; }
        public string? Feature { get; set; }
        public string? UserName { get; set; }
        public string? Action { get; set; }
        public string? ActionState { get; set; }
        public string? State { get; set; }
        public string? CountryName { get; set; }
        public string? IpAddress { get; set; }
        public string? Description { get; set; }
        public bool? IsUserAction { get; set; }


    }
}
