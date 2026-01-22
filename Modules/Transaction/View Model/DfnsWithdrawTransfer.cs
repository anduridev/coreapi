namespace Core.API.Modules.Transaction.View_Model
{
    public class DfnsWithdrawTransfer
    {
        public Data data { get; set; }
        public DateTime date { get; set; }
        public int deliveryAttempt { get; set; }
        public bool deliveryFailed { get; set; }
        public string id { get; set; }
        public string kind { get; set; }
        public string status { get; set; }
        public int timestampSent { get; set; }
    }

    public class Asset
    {
        public int decimals { get; set; }
        public Quotes quotes { get; set; }
        public string symbol { get; set; }
    }

    public class Data
    {
        public TransferRequest transferRequest { get; set; }
    }

    public class Metadata
    {
        public Asset asset { get; set; }
    }

    public class Quotes
    {
    }

    public class RequestBody
    {
        public string amount { get; set; }
        public string kind { get; set; }
        public string to { get; set; }
    }

    public class Requester
    {
        public string appId { get; set; }
        public string userId { get; set; }
    }
    public class TransferRequest
    {
        public DateTime dateBroadcasted { get; set; }
        public DateTime dateConfirmed { get; set; }
        public DateTime dateRequested { get; set; }
        public string fee { get; set; }
        public string id { get; set; }
        public Metadata metadata { get; set; }
        public string network { get; set; }
        public string reason { get; set; }
        public RequestBody requestBody { get; set; }
        public Requester requester { get; set; }
        public string status { get; set; }
        public string txHash { get; set; }
        public string walletId { get; set; }
    }
}
