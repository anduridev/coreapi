using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Security.ViewModels
{
    public class SecurityChanges
    {
        public bool? IsEmailVerification { get; set; }
        public bool? IsPhoneVerified { get; set; }
        public bool? IsLiveVerification { get; set; }
        public bool? IsTwoFactorEnabled { get; set; }
        public bool? IsMfaEnabled { get; set; }

    }
    public class Verify
    {
        [Required(ErrorMessage = "The Code field is required.")]
        public string? Code { get; set; }
    }
    public class Customer2faTicketsemail
    {
        public string ticket_id { get; set; }
        public string ticket_url { get; set; }
    }
    public class CustomertwoFaReponse
    {
        public string id { get; set; }
        public string status { get; set; }
        public DateTime enrolled_at { get; set; }
        public DateTime last_auth { get; set; }
        public string type { get; set; }
        public string auth_method { get; set; }
    }
    public class Auth0TokenGeneration
    {
        public string? client_id { get; set; }
        public string? client_secret { get; set; }
        public string? audience { get; set; }
        public string? grant_type { get; set; }
    }
    public class Customer2faCodeVerfication
    {
        public string? id { get; set; }
        public string? type { get; set; }
        public bool confirmed { get; set; }
        public DateTime created_at { get; set; }
        public DateTime last_auth_at { get; set; }
    }
}
