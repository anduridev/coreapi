namespace Core.API.Modules.Security.ViewModels
{
    public class RateLimitConfig
    {
        public int emailVerificationLimit { get; set; }
        public int phoneVerificationLimit { get; set; }
    }
}
