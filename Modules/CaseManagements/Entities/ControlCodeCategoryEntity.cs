using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities
{
    public class ControlCodeCategoryEntity
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? UserCreated { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        [Required]
        [JsonConverter(typeof(StringEnumConverter))]

        public RecordStatus Status { get; set; }
        public string? Remarks { get; set; }

        public virtual ICollection<ControlCodeEntity>? ControlCodes { get; set; }
    }
}
