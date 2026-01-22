using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class FireblocksGasStation
    {
        public string? Token { get; set; }
        public decimal GasBalance { get; set; }
        public string? Currency { get; set; }
    }
    public class CustomerConverstionBalance
    {
        public string? Coin { get; set; }
        public string? Symbol { get; set; }
        public decimal? Balance { get; set; }
        public List<CustomerCardsBalances> CoinBalances { get; set; }
    }
    public class EURBalance
    {
        public List<CustomerCardsBalances> customerCardsBalances { get; set; }

    }
    public class USDBalance
    {
        public List<CustomerCardsBalances> customerCardsBalances { get; set; }

    }




    public class CustomerCardsBalances
    {
        public Guid CardId { get; set; }
        public string? CardName { get; set; }
        public string? Currency { get; set; }
        public decimal Balance { get; set; }

    }
    public class CustomerCryptoBalance
    {
        public decimal? Balance { get; set; }
        public string? Coin { get; set; }
        public string? Type { get; set; }
        public List<CryptoBalances> CoinBalances { get; set; }

    }
    public class CryptoBalances
    {
        public string? CoinName { get; set; }
        public string? Network { get; set; }
        public decimal Balance { get; set; }

    }
    public class FireblocksGasStationResponse
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("total")]
        public string? Total { get; set; }

        [JsonProperty("balance")]
        public string? Balance { get; set; }

        [JsonProperty("lockedAmount")]
        public string? LockedAmount { get; set; }

        [JsonProperty("available")]
        public string? Available { get; set; }

        [JsonProperty("pending")]
        public string? Pending { get; set; }

        [JsonProperty("frozen")]
        public string? Frozen { get; set; }

        [JsonProperty("staked")]
        public string? Staked { get; set; }

        [JsonProperty("blockHeight")]
        public string? BlockHeight { get; set; }

        [JsonProperty("blockHash")]
        public string? BlockHash { get; set; }
    }
}
