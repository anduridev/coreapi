namespace Core.API.Modules.Common.ViewModel
{
    public class AddressVm
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        //public string? Firstname { get; set; }
        //public string? Lastname { get; set; }
        //public string? Fullname { get; set; }
        public string? FavoriteName { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? PostalCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneCode { get; set; }
        public string? Email { get; set; }
        public bool? IsDefault { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        //public string? Town { get; set; }
    }
    public class TermsAndConditions
    {
        public string? TemplateContent { get; set; }
        public string? RenderTarget { get; set; }
    }
}