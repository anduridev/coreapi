namespace Core.API.Modules.Customer.ViewModels
{
    public class ForgotPassword
    {
        public string? Email { get; set; }
        public string? ClientId { get; set; }
    }

    public class MfaToken
    {
        public string? mfa_token { get; set; }
        public string? otp { get; set; }
        public string? ClientId { get; set; }
    }

    public class Mfaassociate
    {
        public string? mfaToken { get; set; }
        public string? ClientId { get; set; }
    }

    public class LoginViewModel
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? ClientId { get; set; }
        public string? BusinessId { get; set; }
    }
    public class RegisterRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? UserName { get; set; }

        public string? ClientId { get; set; }
        public string? referral_id { get; set; }
        public string? captcha_token { get; set; }
    }
    public class RegisterResponse
    {
        public string? UserId { get; set; }
    }
    public class RefferalLink
    {
        public string? Link { get; set; }
    }
}