using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Security.ViewModels
{
    public class RoleResponse
    {
        public Guid Id { get; set; }
        public string? RoleName { get; set; }
        public string? AppName { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RecordStatus Status { get; set; }

    }
}
