using Core.API.Modules.Common.ViewModel;

namespace Core.API.Modules.Transaction.View_Model
{
    public class WalletDepositViewModel
    {
        public string Pid { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public string Currency { get; set; }
        public RecipientViewModel Sender { get; set; }
        public RecipientViewModel Recipient { get; set; }
        public RemittanceInformation RemittanceInformation { get; set; }
        public string Source { get; set; }
        public string Kind { get; set; }
        public string Status { get; set; }
        public string Added { get; set; }
    }
    public class RemittanceInformation
    {
        public string Ustrd { get; set; }
    }
    public class RecipientViewModel
    {
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Name { get; set; }
        public string Number { get; set; }
        public string ZipCode { get; set; }
    }
}
