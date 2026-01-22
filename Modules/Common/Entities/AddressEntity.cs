namespace NeoBankContainers.Services.Core.API.Modules.Common.Entities
{
    public class AddressEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        //public string? FirstName { get; set; }
        //public string? LastName { get; set; }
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
        public bool? IsDummyAddress { get; set; }
        public Guid? KycId { get; set; }
        public virtual CustomerEntity? Customer { get; set; }
        public string? AddressType { get; set; }
    }
}