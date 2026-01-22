using System;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ViewModels
{
    public class Card
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; } 
        public decimal? Balance { get; set; }
        public string? Number { get; set; }
        public string? Image { get; set; }
        public string? State { get; set; }
    }
    public class CardHistory
    {
        public Guid Id { get; set; }
        public Guid CardWalletId { get; set; }
        public string? CardName { get; set; }
        public string? Action { get; set; }
        public string? CreatedBy { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class Transactions 
    {
        public Guid Id { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? Date { get; set; } 
        public string? VaultOrCardName { get; set; }
        public string? TxType { get; set; } 
        public string? Wallet { get; set; } 
        public string? Type { get; set; } 
        public string? Network { get; set; }
        public decimal? Amount { get; set; }
        public string? State { get; set; }
    }
    public class TransactionDetails
    {
        public Guid Id { get; set; }
        public string? TxId { get; set; }
        public DateTime? Date { get; set; }
        public string? Name { get; set; }
        public decimal? Volume { get; set; }
        public string? Type { get; set; }
        public string? Wallet { get; set; }
        public string? Network { get; set; }
        public string? Amount { get; set; }
        public decimal? Fee { get; set; }
        public string? State { get; set; }
    }
}
