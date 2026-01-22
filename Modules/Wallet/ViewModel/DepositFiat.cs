namespace NeoBankContainers.Services.Core.API.Modules.Wallet.ViewModel
{
    public class DepositFiat
    {
        public Guid Id { get; set; }
        public string? UserName { get; set; }

        public Nullable<Guid> BankId { get; set; }
        public Nullable<Decimal> GrossAmount { get; set; }
        public Nullable<Decimal> ComissionValue { get; set; }
        public Nullable<Decimal> Profit { get; set; }
        public Nullable<Decimal> AmountDeposit { get; set; }
        public Nullable<DateTime> Date { get; set; }
        public string? ReferenceId { get; set; }
        public string? Currency { get; set; }
        public string? State { get; set; }
        public Guid? CustomerId { get; set; }

        public decimal? NetAmount { get; set; }
        public string? Modifiedby { get; set; }
        public string? SenderName { get; set; }
        public string? SenderAccountNumber { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? SenderBankName { get; set; }
        public string? Remarks { get; set; }
        public string? Network { get; set; }
        public string? Name { get; set; }
        public string? BankName { get; set; }
        public string? Email { get; set; }
        public string? AccountType { get; set; }
        public string? Metadata { get; set; }

    }
}
