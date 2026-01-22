using Newtonsoft.Json.Converters;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class ControlCodeEntity
    {
        public Guid Id { get; set; }
        public Guid ControlCodeCategoryId { get; set; }
        public string? CodeKey { get; set; }
        public string? CodeValue { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UserCreated { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        [Required]
        [JsonConverter(typeof(StringEnumConverter))]

        public RecordStatus Status { get; set; }
        public int? RecOrder { get; set; }
        public int? No { get; set; }
        public string? Text { get; set; }

        public virtual ControlCodeCategoryEntity? ControlCodeCategory { get; set; }
    }
}
