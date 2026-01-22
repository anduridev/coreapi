using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class InvoiceEntity
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid CustomerWalletId { get; set; }
        public Guid MerchantId { get; set; }
        public string? PaymentType { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? OrderId { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? Network { get; set; }
        public bool? IsClientWillPayComission { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime DueDate { get; set; }
        public string? CompanyName { get; set; }
        public string? ClientName { get; set; }
        public string? Emails { get; set; }
        public string? Country { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? TaxIdentificationNumber { get; set; }
        public string? InvoiceCurrency { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? AmountWithoutTax { get; set; }
        public decimal? DueAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? Commissiosn { get; set; }
        public string? PaymentLink { get; set; }
        public int? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public bool? IsCryptoTransfer { get; set; }
        public string? InvoiceState { get; set; }
        public decimal? TotalDiscount { get; set; }
        [StringLength(4000, MinimumLength = 1, ErrorMessage = "Remarks must be between 1 and 4000 characters.")]
        public string? Remarks { get; set; }
        public string? PaymentShortLink { get; set; }

        // Navigation properties
        public virtual CustomerEntity CustomerEntity { get; set; }
        public virtual List<InvoiceDetailsEntity> InvoiceDetails { get; set; }
        public virtual CustomerWallet CustomerWallet { get; set; }
       // public virtual MerchantEntity MerchantEntity { get; set; }
    }
}
