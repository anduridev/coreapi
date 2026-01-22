namespace Core.API.Modules.Transaction.View_Model
{
    public class ExternalWalletModel
    {
        public string type { get; set; }
        public string tenantId { get; set; }
        public long timestamp { get; set; }
        public ExternalWalletData data { get; set; }
    }
    public class ExternalWalletData
    {
        public string assetId { get; set; }
        public string walletId { get; set; }
        public string walletName { get; set; }
        public string address { get; set; }
        public string tag { get; set; }
        public int activationTime { get; set; }
    }
}
