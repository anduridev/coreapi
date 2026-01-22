using NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class TransactionsData
    {
        public string? TxId { get; set; }
        public decimal? RateInBase { get; set; }
        public decimal? Price { get; set; }
        public string? TxSource { get; set; }
        public string? TxSubType { get; set; }
        public string? TxType { get; set; }
        public decimal? comissions { get; set; }
        public string? status { get; set; }
        public string? txRefId { get; set; }        
        public decimal? convertedusdamount { get; set; }
        public decimal? Fee { get; set; }
        public decimal? depoitAmount { get; set; }
        public string? SourceWallet { get; set; }
        public decimal? Amount { get; set; }         
        public decimal? Profit { get; set; }         
        public decimal? CompanyProfit { get; set; }         
        public decimal? AffilateFee { get; set; }         
        public decimal? AffilateFeePercentage { get; set; }         
          
 
    }


  
}

    

