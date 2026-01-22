namespace Core.API.Modules.Wallet.ViewModel
{
    public class DepositFiatState
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public string? State { get; set; }
        public string? ModifiedBy{ get; set; }
        public string? Metadata { get; set; }
        public string? Remarks { get; set; }
    }
    public class CreatePaymentRequest
    {
        public string paymentScheme { get; set; }
        public string amount { get; set; }
        public string fromId { get; set; }
        public string toId { get; set; }
        public string reference { get; set; }
        public string BankType { get; set; }
    }

    public class PaymentState
    {
        public Guid Id { get; set; }
        public string? State { get; set; }
        public string? ModifiedBy { get; set; }
        public string? Metadata { get; set; }
    }

}
