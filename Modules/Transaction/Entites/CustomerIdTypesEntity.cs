using System;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class CustomerIdTypesEntity
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? IdType { get; set; }
        public string? IdNumber { get; set; }
        public string? Url { get; set; }
        public long? ImageId { get; set; }
        public int? Recorder { get; set; }
        public string? ProfilePicFront { get; set; }
        public string? ProfilePicBack { get; set; }
        public string? Signature { get; set; }
        public DateTime? DocExpiryDate { get; set; }
        public string? Biometric { get; set; }
        public string? ProfileImage { get; set; }
        public string? BackDocImage { get; set; }
        public string? HandHoldCardImage { get; set; }






        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? TypeId { get; set; }
        public string? ProductType { get; set; }
        public string? MobileCode { get; set; }
        public string? MobileNumber { get; set; }
        public bool? IsDefault { get; set; }


        public DateTime? DocIssueDate { get; set; }
        public string? IpAdress { get; set; }
        public string? Occupation { get; set; }
        public decimal? AnnualSalary { get; set; }
        public string? AccountPurpose { get; set; }
        public decimal? ExpectedMonthlyVolume { get; set; }
        public string? Country { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
    }
}
