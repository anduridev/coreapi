using Yellowblock.Utils;

namespace Core.API.Modules.Kyc.Entites
{
    public class TenantConfigurationEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? ValueOrJson { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime CreatedBy { get; set; }  
        public RecordStatus? Status { get; set; }
    }
}
