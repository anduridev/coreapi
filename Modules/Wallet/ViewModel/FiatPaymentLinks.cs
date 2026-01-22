namespace Core.API.Modules.Wallet.ViewModel
{
    public class KendoGridResult<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int Total { get; set; } = 0;
        public object? AggregateResults { get; set; } = null;
        public object? Errors { get; set; } = null;
    }
    public class FiatPaymentLinksResponse
    {
        public List<FiatPaymentLinks> Data { get; set; }
        public int Total { get; set; }
        public object AggregateResults { get; set; }
        public object Errors { get; set; }
    }
    public class FiatPaymentLinks
    {
        public Guid Id { get; set; }
        public string? InvoiceNo { get; set; }
        public string? CustomerName { get; set; }
        public decimal? Amount { get; set; }
        public string? Status { get; set; }
        public string? PaymentLink { get; set; }
        public string? Image { get; set; }
        public string? Currency { get; set; }
        public string? Type { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class WalletsData
    {
        public Guid? Id { get; set; }
        public string? Currency { get; set; }
        public string? CurrencyType { get; set; }
        public string? AccNoorCryptoAddress { get; set; }
        public string? AccountStatus { get; set; }
        public string? Logo { get; set; }
    }
}