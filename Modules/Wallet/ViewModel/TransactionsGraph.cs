namespace Core.API.Modules.Wallet.ViewModel
{
    public class TransactionsGraph
    {
        public List<TransactionType>? TransactionsModels { get; set; }
    }
    public class TransactionType
    {
        public string? Name { get; set; }
        public bool ColorByPoint { get; set; }
        public List<WeeklyTransactions>? Data { get; set; }
        public string? Color { get; internal set; }
    }
    public class WeeklyTransactions
    {
        public string? Name { get; set; }
        public double YAxis { get; set; }
        public string? Color { get; set; }
    }
}
