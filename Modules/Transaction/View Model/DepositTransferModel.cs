using Newtonsoft.Json;

namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{
    public class DepositTransferModel
    {

        public string? type { get; set; }

        public Data data { get; set; }

    }

    public class Data
    {
        public string? assetId { get; set; }
        public Source source { get; set; }
        public Destination destination { get; set; }
        public double? amount { get; set; }
        public double? networkFee { get; set; }
        public string? feeCurrency { get; set; }
        public string? sourceAddress { get; set; }
        public string? destinationAddress { get; set; }
        public string? status { get; set; }
        public string? txHash { get; set; }
        public string? subStatus { get; set; }
        public string? operation { get; set; }
        public string? externalTxId { get; set; }
        public string? note { get; set; }


    }

    public class Source
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("subType")]
        public string? SubType { get; set; }
    }
    public class Destination
    {
        public string? id { get; set; }
        public string? type { get; set; }
        public string? name { get; set; }
    }


    public class CallBackTransferModel
    {
        public string? TransactionHas { get; set; }
        public string? externalTxId { get; set; }
        public string? status { get; set; }
        public string? subStatus { get; set; }
        public string? operation { get; set; }
        public string? feeCurrency { get; set; }
        public decimal? networkFee { get; set; }
        public string? DestinationAddress { get; set; }
        public string? Asset { get; set; }
    }

}
