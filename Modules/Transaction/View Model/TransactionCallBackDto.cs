namespace Core.API.Modules.Transaction.View_Model
{
    public class TransactionCallBackDto
    {
        public string? orderNo { get; set; }
        public string? merchantOrderNo { get; set; }
        public string? cardNo { get; set; }
        public string? currency { get; set; }
        public string? amount { get; set; }
        public string? fee { get; set; }
        public string? receivedAmount { get; set; }
        public string? receivedCurrency { get; set; }
        public string? type { get; set; }
        public string? status { get; set; }
        public string? remark { get; set; }
        public long transactionTime { get; set; }


        public string? cardNumber { get; set; }
        public string? originOrderNo { get; set; }
        public string? typeStr { get; set; }
        public string? subType { get; set; }
        public string? subTypeStr { get; set; }
        public string? statusStr { get; set; }
        public string? description { get; set; }

    }


    public class WalletTransactionCallBackDto
    {
        public string? orderNo { get; set; }
        public string? needDepositTxAmount { get; set; }
        public string? txAmount { get; set; }
        public string? feeRate { get; set; }
        public string? fee { get; set; }
        public string? fixedFee { get; set; }
        public string? currency { get; set; }
        public string? receivedAmount { get; set; }
        public string? receivedCurrency { get; set; }
        public string? type { get; set; }
        public string? chain { get; set; }
        public string? fromAddress { get; set; }
        public string? toAddress { get; set; }
        public string? txId { get; set; }
        public int? block { get; set; }
        public long? confirmTime { get; set; }
        public string? status { get; set; }
        public string? remark { get; set; }
        public long? createTime { get; set; }
        public long? updateTime { get; set; }

    }


    public class ProviderCoinBalance
    {
        public string? Coin { get; set; }
        public decimal Balance { get; set; }
    }


    public class CardTransactionDto
    {
        public string? cardNo { get; set; }
        public string? tradeNo { get; set; }
        public string? originTradeNo { get; set; }
        public string? currency { get; set; }
        public string? amount { get; set; }
        public string? merchantName { get; set; }
        public string? values { get; set; }
        public string? type { get; set; }
        public string? transactionTime { get; set; }
        public string? description { get; set; }
        public string? expirationTime { get; set; }
    }


    public class CardFeeTransaction
    {
        public string cardNo { get; set; }
        public string tradeNo { get; set; }
        public string originTradeNo { get; set; }
        public string currency { get; set; }
        public string amount { get; set; }
        public string type { get; set; }
        public string deductionSourceFunds { get; set; }
        public string status { get; set; }
        public string statusStr { get; set; }
        public long transactionTime { get; set; }
    }


    public class CardHolderDto
    {
        public int holderId { get; set; }
        public string merchantOrderNo { get; set; }
        public int cardTypeId { get; set; }
        public string email { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string statusFlowLocation { get; set; }
        public string status { get; set; }
        public string respMsg { get; set; }
    }


    public class AuthTransactionDto
    {
        public string cardNo { get; set; }
        public string tradeNo { get; set; }
        public string originTradeNo { get; set; }
        public string currency { get; set; }
        public string amount { get; set; }
        public string authorizedAmount { get; set; }
        public string authorizedCurrency { get; set; }
        public string fee { get; set; }
        public string feeCurrency { get; set; }
        public string crossBoardFee { get; set; }
        public string crossBoardFeeCurrency { get; set; }
        public string settleAmount { get; set; }
        public string settleCurrency { get; set; }
        public string settleDate { get; set; }
        public string merchantName { get; set; }
        public MerchantData? merchantData { get; set; }

        public string type { get; set; }
        public string typeStr { get; set; }
        public string status { get; set; }
        public string statusStr { get; set; }
        public long transactionTime { get; set; }
        public string description { get; set; }
    }

    public class MerchantData
    {
        public string? name { get; set; }
        public string? categoryCode { get; set; }
        public string? country { get; set; }
    }
}
