using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CryptoTransactions
    {
        public Guid? Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? TxId { get; set; }
        public string? TxType{ get; set; }
        public DateTime? Date { get; set; }
        public string? Type { get; set; }
        public string? WalletCode { get; set; }
        public decimal? Amount { get; set; }
        public string? State { get; set; }
    }
}
