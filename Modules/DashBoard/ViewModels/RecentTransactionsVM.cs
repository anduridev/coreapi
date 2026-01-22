using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class RecentTransactionsVM
    {
        public string? TransactionId { get; set; }
        public DateTime? Date { get; set; }
        public string? TransactionType { get; set; }
        public string? Type { get; set; }
        public string? Wallet { get; set; }
        public decimal? Value { get; set; }
        public string? Status { get; set; }
    }
}