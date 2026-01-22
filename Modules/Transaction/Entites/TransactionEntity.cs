using Core.API.Modules.Transaction.Entites;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Entites
{
    public class TransactionEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? CustomerWalletId { get; set; }
        public Guid? PayReceiveABId { get; set; }
        public Guid? ProductId { get; set; }
        public DateTime? TxDate { get; set; }
        public string? TxId { get; set; }
        public string? TxRef { get; set; }
        public string? TxSource { get; set; }
        public string? TxType { get; set; }
        public string? TxSubType { get; set; }
        public string? TxWallet { get; set; }
        public string? TxWith { get; set; }
        public string? AccNoOrCryptoAddress { get; set; }
        public string? Network { get; set; }
        public decimal? RateinBase { get; set; }
        public decimal? Price { get; set; }
        public decimal? Volume { get; set; }
        public decimal? Before { get; set; }
        public decimal? Amount { get; set; }
        public decimal? NetAmount { get; set; }
        public decimal? After { get; set; }
        public decimal? Comission { get; set; }
        public decimal? Fee { get; set; }
        public decimal? Profit { get; set; }
        public string? Remarks { get; set; }
        public string? State { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? TxTradeNo { get; set; }
        public string? TxActionFrom { get; set; }
        public string? Action { get; set; }
        public string? Note { get; set; }
        public Guid? DepositRefId { get; set; }
        public int? Status { get; set; }
        public string? AdminState { get; set; }
        public bool? IsCompleted { get; set; }
        public Guid? TypeId { get; set; }
        public string? SourceWallet { get; set; }
        public decimal? OurCost { get; set; }
        public string? SellOrderId { get; set; }
        public decimal? AffilateFee { get; set; }
        public decimal? AffilateFeePercentage { get; set; }
        public decimal? TotalComission { get; set; }
        public decimal? FreightFee { get; set; }
        public Guid? CardRechargeId { get; set; }
        public string? PaymentType { get; set; }
        public Guid? AffilateCustomerId { get; set; }
        public Guid? MerchantId { get; set; }
        public string? ProductType { get; set; }
        public decimal? FlatFee { get; set; }
        public string? CommissionJson { get; set; }
        public decimal? NetProfit { get; set; }
        public decimal? CompanyProfit { get; set; }
        public string? SenderName { get; set; }
        public string? SenderAccountNumber { get; set; }
        public string? SenderBankName { get; set; }
        public string? TransactionStatus { get; set; }
        public string? TransactionReferenceId { get; set; }
        public decimal? PreSettlementAmount { get; set; }
        public DateTime? PreSettlementDate { get; set; }
        public string? AMLStatus { get; set; }
        public string? AMLRemarks { get; set; }
        public decimal? RiskScore { get; set; }
        public string? AMLProvider { get; set; }
        public DateTime? ModifiedDate { get; set; }



        public string? MerchantName { get; set; }
        public string? MccCode { get; set; }
        public string? MccCategory { get; set; }
        public string? MarchantCountry { get; set; }
        public int? RetryCount { get; set; }
        public string? PaymentStatus { get; set; }
        public string? TXActionType { get; set; }

        public bool? IsFundsReversal { get; set; }
        public decimal? NetProfitInBase { get; set; }
        public decimal? CompanyProfitInBase { get; set; }
        public Guid? CustomerWalletMasterId { get; set; }
        public decimal? TotalReferelAmount { get; set; }
        public string? ReferenceLevels { get; set; }
        public string? ReferenceType { get; set; }
        public decimal? FirstRechargeFee { get; set; }

        public decimal? ToValueBefore { get; set; }
        public decimal? ToValue { get; set; }
        public decimal? ToValueAfter { get; set; }
    }


    public class CryptobackRequidModel
    {
        public bool IsCryptobackRequired { get; set; }
    }

    public class CardTransReqDto
    {
        public string? notifyType { get; set; }
        public string? taskId { get; set; }
        public string? cardId { get; set; }
        public string? currency { get; set; }
        public string? amount { get; set; }
        public string? status { get; set; }
        public string? remarks { get; set; }
        public string? transactionDate { get; set; }
        public string? originalTransactionId { get; set; }
        public string? fee { get; set; }
    }

    public class CashBackModel
    {
        public Guid TransactionId { get; set; }
        public bool IsAdmin { get; set; }

    }
}
