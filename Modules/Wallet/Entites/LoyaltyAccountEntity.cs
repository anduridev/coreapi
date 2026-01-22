namespace Core.API.Modules.Wallet.Entites
{
    public class LoyaltyAccountEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public long ExperiencePoints { get; set; }
        public Guid TierId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
