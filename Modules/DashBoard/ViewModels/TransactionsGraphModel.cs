using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class TransactionsGraphModel
    {
        public List<TransactionTypeModel> TransactionsModels { get; set; }
    }

    public class TransactionTypeModel
    {
        public string? Name { get; set; }
        public bool ColorByPoint { get; set; }
        public List<MonthlyTransactionsModel> Data { get; set; }
        public string? Color { get; internal set; }
    }

    public class MonthlyTransactionsModel
    {
        public string? Name { get; set; }
        public double YAxis { get; set; }
        public string? Color { get; set; }
    }


    public class PaymentsTransactionGraph
    {
        public string? Date { get; set; }
        public double Amount { get; set; }
    }

    public class CardsDashboardGraph
    {
        public List<PaymentsTransactionGraph> TopUp { get; set; }
        public List<PaymentsTransactionGraph> Consume { get; set; }
    }


    public class ClientLogo
    {
        public string? DarkThemeLogo { get; set; }
        public string? LightThemeLogo { get; set; }
        public string? DocumentFavicon { get; set; }
    }

    public class RootObject
    {
        public List<ArthaPayConfigurationclass> FetchFromExchange { get; set; }
    }

    public class ArthaPayConfigurationclass
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
    }



}
