using System.Collections.Generic;
using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class GetMerchantVM
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? MerchantName { get; set; }
        public decimal? MarchantTotalBanlance { get; set; }
        public bool? IsDefault { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public decimal? AmountInUSD { get; set; }
        public List<MerchantDetail> MerchantsDetails { get; set; }
    }
    public class MerchantDetail
    {
        public Guid? Id { get; set; }
        public string? Coin { get; set; }
        public string? Code { get; set; }
        public string? CoinName { get; set; }
        public string? Logo { get; set; }
        public decimal? Balance { get; set; }
        public decimal? OneCoinValue { get; set; }
        public decimal? AmountInUSD { get; set; }
        public List<CoinNetworks> Networks { get; set; }
    }



    public class CoinNetworks
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? CoinName { get; set; }
        public string? Logo { get; set; }
        public decimal? Balance { get; set; }
        public Guid? CustomerWalletId { get; set; }
        public decimal? MinLimit { get; internal set; }
        public decimal? MaxLimit { get; internal set; }
    }
}
