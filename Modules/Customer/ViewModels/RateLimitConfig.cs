namespace Core.API.Modules.Customer.ViewModels
{
    public class RateLimitConfig
    {
        public int emailVerificationLimit { get; set; }
        public int phoneVerificationLimit { get; set; }
        public string SupportEmail { get; set; }
    }

  
}
