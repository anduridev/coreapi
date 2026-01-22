namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class PayeesKpi
    {
        public string? Name { get; set; }
        public decimal? Value { get; set; }
        public bool IsCount { get; set; }
    }

    public class TransactionsGraph
    {
        public List<TransactionType>? TransactionsModels { get; set; }
    }

    public class TransactionType
    {
        public string? Name { get; set; }
        public bool ColorByPoint { get; set; }
        public List<MonthlyTransactions>? Data { get; set; }
        public string? Color { get; internal set; }
    }

    public class MonthlyTransactions
    {
        public string? Name { get; set; }
        public int YAxis { get; set; }
        public string? Color { get; set; }
    }
}
