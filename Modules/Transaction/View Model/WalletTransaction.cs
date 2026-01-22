using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class WalletTransaction
    {
        public Guid? Id { get; set; }
        public string? TxId { get; set; }
        public DateTime? Date { get; set; }
        public string? Network { get; set; }
        public string? Type { get; set; }
        public string? Code { get; set; }
        public decimal? Fee { get; set; }
        public decimal? Amount { get; set; }
        public decimal? NetAmount { get; set; }
        public string? State { get; set; }
        public string? WalletAddress { get; set; }
        public bool? IsWhiteListed { get; set; }


    }




    public class BankTransactions
    {
        public Guid? Id { get; set; }
        public string? TxId { get; set; }
        public Guid? CustomerId { get; set; }
        public DateTime? Date { get; set; }
        public string? Type { get; set; }
        public string? WalletCode { get; set; }
        public decimal? Value { get; set; }
        public string? Status { get; set; }
    }
}
