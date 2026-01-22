namespace Core.API.Modules.Transaction.View_Model
{
    public class UtilaPayload
    {
        public string id { get; set; }
        public string vault { get; set; }
        public string type { get; set; }
        public Details details { get; set; }
        public string resourceType { get; set; }
        public string resource { get; set; }
    }
    public class Details
    {
        public TransactionStateUpdated transactionStateUpdated { get; set; }
    }
    public class TransactionStateUpdated
    {
        public string newState { get; set; }
    }
}
