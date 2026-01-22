using System.ComponentModel.DataAnnotations;

namespace Core.API.Modules.Kyc.Entities
{
    public class MetadataEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string? Type { get; set; }
        public Guid TypeId { get; set; }
        public string? Data { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
