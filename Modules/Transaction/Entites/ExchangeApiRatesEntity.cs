namespace Core.API.Modules.Transaction.Entites
{
    public class ExchangeApiRatesEntity
    {
        public int Id { get; set; }
        public string? FromCoin { get; set; }
        public string? ToCoin { get; set; }
        public decimal Rate { get; set; }
        public DateTime? Date { get; set; }
        public decimal? price_change_percentage_24h { get; set; }

    }
}
