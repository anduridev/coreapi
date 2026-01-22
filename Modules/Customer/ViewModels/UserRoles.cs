namespace Core.API.Modules.Customer.ViewModels
{
    public class UserRoles
    {
        public Guid Id { get; set; }
        public Guid RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? PhoneCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime Createdon { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? Modifiedon { get; set; }
        public string? Remarks { get; set; }
        public int? Status { get; set; }
        public string? UserId { get; set; }
        public Guid? AppId { get; set; }
        public string? Metadata { get; set; }
    }
}
