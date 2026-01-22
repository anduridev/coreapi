using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class DashboardTransactions
    {
        public Guid? TransactionId { get; set; }
        public string? Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime? DateTime { get; set; }
        public string? State { get; set; }
        public string? WalletCode { get; set; }

    }
}
