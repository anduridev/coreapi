using System;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{

    public class AuthoBarrerToken
    {
        public string? access_token { get; set; }
        public string? scope { get; set; }
        public int expires_in { get; set; }
        public string? token_type { get; set; }
    }
    public class VerifyEmail
    {
        public string? user_id { get; set; }
    }
    public class VerifyEmailResponce
    {
        public string? type { get; set; }
        public string? status { get; set; }
        public DateTime created_at { get; set; }
        public string? id { get; set; }
    }
    public class VerifyEmailValidation
    {
        public int statusCode { get; set; }
        public string? error { get; set; }
        public string? message { get; set; }
        public string? errorCode { get; set; }
    }
}