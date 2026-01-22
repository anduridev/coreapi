namespace Core.API.Modules.Memberships.ViewModel
{
    public class Confirm
    {
        public string? Coin { get; set; }
        public string? Network { get; set; }
        public string? Address { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal? Amount { get; set; }
        public Guid? CustomerWalletId { get; set; }
    }
}
