using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PayeesSummary
    {
        public Guid Id { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "FavoriteName must have min length of 1 and max length of 100")]
        public string? FavoriteName { get; set; }
        public string? Type { get; set; }
        public string? Currency { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "State must have min length of 1 and max length of 100")]
        public string? State { get; set; }
        public string? Network { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RecordStatus Status { get; set; }
        public string? WalletAddress { get; set; }
        public string? AccountType { get; set; }
        public string? IsCoolingPeriod { get; set; }
        public bool IsEditable { get; set; }
        public string? AccountNoOrAddress { get; set; }
        public string? Name { get; set; }
        public string? ProviderStatus { get; set; }
    }
}
