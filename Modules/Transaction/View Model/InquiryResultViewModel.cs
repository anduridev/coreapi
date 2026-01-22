namespace Core.API.Modules.Transaction.View_Model
{
    public class InquiryResultViewModel
    {
        public string latestTransactionStatus { get; set; }
        public string originalPartnerReferenceNo { get; set; }
        public string originalReferenceNo { get; set; }
        public AdditionalInfoViewModel additionalInfo { get; set; }
        public AmountViewModel amount { get; set; }
        public DateTime finishedTime { get; set; }
    }
    public class AdditionalInfoViewModel
    {
        public string paymentNtb { get; set; }
        public string channel { get; set; }
    }
    public class AmountViewModel
    {
        public string currency { get; set; }
        public string value { get; set; }
    }
}
