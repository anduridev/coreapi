namespace Core.API.Modules.Wallet.Entites
{
    public class ExchangeApiRatesEntity
    {
        public int Id { get; set; }
        public string? FromCoin { get; set; }
        public string? ToCoin { get; set; }
        public decimal Rate { get; set; }
        public DateTime? Date { get; set; }
    }
}
