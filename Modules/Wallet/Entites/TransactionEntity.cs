using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Entites
{
    public class TransactionEntity
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? CustomerWalletId { get; set; }
        public Guid? PayReceiveABId { get; set; }
        public Guid? MerchantId { get; set; }
        public Guid? TypeId { get; set; }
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
        public decimal? After { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? Comission { get; set; }
        public decimal? Fee { get; set; }
        public decimal? FlatFee { get; set; }
        public string? CommissionJson { get; set; }
        public decimal? AffilateFee { get; set; }
        public decimal? AffilateFeePercentage { get; set; }
        public decimal? Profit { get; set; }
        public string? Remarks { get; set; }
        public string? State { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? TxTradeNo { get; set; }
        public string? TxActionFrom { get; set; }
        public string? Action { get; set; }
        public Guid? ProductId { get; set; }
        public RecordStatus? Status { get; set; }
        public bool? IsCompleted { get; set; }
        public string? Note { get; set; }
        public string? AdminState { get; set; }
        public string? SourceWallet { get; set; }
        public decimal? OurCost { get; set; }
        public string? SellOrderId { get; set; }
        public decimal? FirstRechargeFee { get; set; }
        public decimal? TotalComission { get; set; }
        public decimal? FreightFee { get; set; }
        public string? ProductType { get; set; }
        public string? SenderName { get; set; }
        public string? SenderAccountNumber { get; set; }
        public string? SenderBankName { get; set; }
        public decimal? NetProfit { get; set; }
        public decimal? CompanyProfit { get; set; }

        public Guid? AffilateCustomerId { get; set; }
        public string? PaymentType { get; set; }
        public string? AMLStatus { get; set; }
        public string? TransactionReferenceId { get; set; }
        public string? TXActionType { get; set; }
        public string? IpAddress { get; set; }
        public decimal? NetProfitInBase { get; set; }
        public decimal? CompanyProfitInBase { get; set; }
        public Guid? CustomerWalletMasterId { get; set; }
        public decimal? TotalReferelAmount { get; set; }
       // public string? RefLevels { get; set; }

        public string? ReferenceLevels { get; set; }
        public string? ReferenceType { get; set; }
        public virtual CustomerWalletEntity? CustomerWalletEntity { get; set; }
    }
}