using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class CryptoTransactionsGraphs
    {
        public List<cryptoTransactions> cryptoTransactions { get; set; }
        public List<CryptoTransactionsummary> cryptoTransactionsummaries { get; set; }
        public List<CryptoTransactionYear> cryptoTransactionYears { get; set; }
    }
    public class cryptoTransactions
    {
        public decimal? Amount { get; set; }
        public decimal? PlatFromFee { get; set; }
        public decimal? ProviderFee { get; set; }
        public decimal? FreightFee { get; set; }
        public decimal? FirstRechargeFee { get; set; }
        public decimal? AffiliateFee { get; set; }
        public decimal? Profit { get; set; }
        public decimal? GasFee { get; set; }
        public decimal? NetProfit { get; set; }
    }

    public class CryptoTransactionsummary
    {
        public DateTime? MonthYear { get; set; }
        public decimal? Amount { get; set; }
        public string? Action { get; set; }
    }
    public class CryptoTransactionYear
    {
        public int? Year { get; set; }

    }
    public class TranscationGraphYear
    {
        public string? name { get; set; }
        public decimal? yAxis { get; set; }
        public string? color { get; set; }
    }

    public class TransactionsGraphViewModel
    {
        public List<TransactionsGrpahModel> transactionsModels { get; set; }
        public cryptoTransactions CryptoTransactions { get; set; }
    }

    public class TransactionsGrpahModel
    {

        public string? name { get; set; }
        public bool colorByPoint { get; set; }
        public int? year { get; set; }
        public List<TranscationGraphYear> data { get; set; }
        public string? color { get; set; }
    }

}
