namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Entities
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
        public DateTime? DocIssueDate { get; set; }
        public string? ProfileImage { get; set; }
        public string? BackDocImage { get; set; }
        public string? HandHoldCardImage { get; set; }
        public string? Biometric { get; set; }
        public Guid? TypeId { get; set; }
        public bool? IsDefault { get; set; }
        public string? ProductType { get; set; }
        public Guid? ProductId { get; set; }
        public DateTime? DocUploadedDate { get; set; }
    }
}
