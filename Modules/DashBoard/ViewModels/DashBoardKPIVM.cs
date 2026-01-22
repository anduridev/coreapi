using Newtonsoft.Json;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class FBBalance
    {
        public decimal Amount { get; set; }
        public List<FBBalDetails> FBBalDetails { get; set; }
    }
    public class FBBalDetails
    {
        public string? Coin { get; set; }
        public decimal? Amount { get; set; }
    }
    public class TotalBalnceModel
    {

        [JsonProperty("id")]
        public string? Id { get; set; }
        [JsonProperty("total")]
        public string? Total { get; set; }
        [JsonProperty("pending")]
        public string? Pending { get; set; }


        [JsonProperty("lockedAmount")]
        public string? LockedAmount { get; set; }
        [JsonProperty("available")]
        public string? Available { get; set; }



        [JsonProperty("frozen")]
        public string? Frozen { get; set; }
        [JsonProperty("totalStakedCPU")]
        public string? TotalStakedCPU { get; set; }


        [JsonProperty("totalStakedNetwork")]
        public string? TotalStakedNetwork { get; set; }
        [JsonProperty("selfStakedCPU")]
        public string? SelfStakedCPU { get; set; }



        [JsonProperty("pendingRefundCPU")]
        public string? PendingRefundCPU { get; set; }
        [JsonProperty("pendingRefundNetwork")]
        public string? PendingRefundNetwork { get; set; }


        [JsonProperty("blockHeight")]
        public string? BlockHeight { get; set; }
        [JsonProperty("blockHash")]
        public string? BlockHash { get; set; }
    }
    public class DashboardKPIVM
    {
        public string? Name { get; set; }
        public string? Icon { get; set; }
        public string? Type { get; set; }
        public decimal Balance { get; set; }
        public string? Color { get; set; }
        public string? Info { get; set; }
        public bool IsCount { get; set; }
    }
    public class KrakenModel
    {
        public decimal Amount { get; set; }
        public List<FireblocksAsset> Assets { get; set; } = new List<FireblocksAsset>();


        [JsonProperty("result")]
        public object Result { get; set; }
    }
    public class PortfolioBalanceResponse
    {
        public decimal TotalAssetsInUsd { get; set; }
        public decimal TotalBalance { get; set; }
    }

    public class FireblocksAsset
    {
        public string Id { get; set; }
        public string Balance { get; set; }
        public decimal Available { get; set; }
        public decimal LockedAmount { get; set; }
        public decimal Pending { get; set; }
        public decimal Frozen { get; set; }
        public decimal Staked { get; set; }
        public string BlockHeight { get; set; }
        public string BlockHash { get; set; }
    }

}