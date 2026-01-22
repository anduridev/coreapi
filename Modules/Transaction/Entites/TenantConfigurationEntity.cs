using Yellowblock.Utils;

namespace Core.API.Modules.Transaction.Entites
{
    public class TenantConfigurationEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? ValueOrJson { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public bool? Status { get; set; }
    }
}
