namespace Core.API.Modules.Common.Entities
{
    public class TenantConfiguration
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? ValueorJson { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Createdby { get; set; }
        public bool Status { get; set; }
    }
}
