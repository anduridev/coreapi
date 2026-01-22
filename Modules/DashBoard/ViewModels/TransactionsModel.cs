using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class TransactionsModel
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? TxWallet { get; set; }
        public string? TxsubType { get; set; }
        public string? Network { get; set; }
        public string? State { get; set; }
        public decimal? Volume { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
