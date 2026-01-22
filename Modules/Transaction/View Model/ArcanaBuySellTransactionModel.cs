using System.Collections.Generic;
using System;


namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{


    public class ArcanaModel
    {
        public string? data { get; set; }
    }




    public class WebhookData
    {
        public string? id { get; set; }
        public string? walletAddress { get; set; }
        public string? status { get; set; }
        public string? fiatCurrency { get; set; }
        public string? cryptoCurrency { get; set; }
        public string? partnerCustomerId { get; set; }
        public string? isBuyOrSell { get; set; }
        public decimal? fiatAmount { get; set; }
        public string? network { get; set; }
        public decimal? cryptoAmount { get; set; }
        public decimal? totalFeeInFiat { get; set; }

    }


}
