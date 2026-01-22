using System;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels
{
    public class Graph
    {

            public List<string>? labels { get; set; }
            public List<decimal> values1 { get; set; }
            public List<decimal> values2 { get; set; }
        
    }

    public class PaymentGraph
    {

        public List<string>? labels { get; set; }
        public List<int> values1 { get; set; }
        public List<int> values2 { get; set; }

    }
    public class GraphVM
    {
        public Guid CustomerId { get; set; }
        public int TransactionYear { get; set; }
        public string? TransactionMonth { get; set; }
        public decimal CryptoTransactions { get; set; }
        public decimal FiatTransactions { get; set; }


    }
}
