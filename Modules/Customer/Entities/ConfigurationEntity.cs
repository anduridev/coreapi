using Yellowblock.Utils;

namespace Core.API.Modules.Customer.Entities
{
    public class ConfigurationEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Key { get; set; }
        public string? Value { get; set; }
        public string? Description { get; set; }
        public RecordStatus? Status { get; set; }
    }
}
