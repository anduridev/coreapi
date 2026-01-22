using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CustomerTransactionStatus
    {
        public Guid Id { get; set; }
        public string? TransactionStatus { get; set; }
        public DateTime Date { get; set; }
    }
}
