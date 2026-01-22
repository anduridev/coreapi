using System.Text.Json.Serialization;
using Yellowblock.Utils;

namespace Core.API.Modules.Customer.ViewModels
{
    public class UsersSummary: Users
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RecordStatus Status { get; set; }
    }

    public class Users
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? RoleName { get; set; }

    }
}
