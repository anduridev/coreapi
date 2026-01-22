namespace Core.API.Modules.Wallet.Entites
{
    public class LoyaltyWallet
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal Balance { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
