using System;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities
{
    public class InvoiceDetailsEntity
    {
        public Guid Id { get; set; }
        public Guid InvoiceId { get; set; }
        public string? ItemName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int? Status { get; set; }
        public decimal? TaxPercentage { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public virtual InvoiceEntity Invoices { get; set; }
    }
}