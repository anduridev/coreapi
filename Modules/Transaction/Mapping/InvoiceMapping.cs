using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Transaction.Entites;

namespace Core.API.Modules.Transaction.Mapping
{
    public class InvoiceMapping : IEntityTypeConfiguration<InvoiceEntity>
    {
        public void Configure(EntityTypeBuilder<InvoiceEntity> builder)
        {
            builder.ToTable("Invoice", "Master");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Id).IsRequired();
            builder.Property(i => i.CustomerId).IsRequired();
            builder.Property(i => i.CustomerWalletId).IsRequired();
            //builder.Property(i => i.MerchantId).IsRequired();
            builder.Property(i => i.PaymentType);
            builder.Property(i => i.InvoiceNumber);
            builder.Property(i => i.OrderId);
            builder.Property(i => i.Amount).HasPrecision(36, 18);
            builder.Property(i => i.Currency);
            builder.Property(i => i.Network);
            builder.Property(i => i.IsClientWillPayComission);
            builder.Property(i => i.IssuedDate).IsRequired().HasColumnType("DateTime2(7)");
            builder.Property(i => i.DueDate).IsRequired().HasColumnType("DateTime2(7)");
            builder.Property(i => i.CompanyName);
            builder.Property(i => i.ClientName);
            builder.Property(i => i.Emails);
            builder.Property(i => i.Country);
            builder.Property(i => i.StreetAddress);
            builder.Property(i => i.City);
            builder.Property(i => i.State);
            builder.Property(i => i.ZipCode);
            builder.Property(i => i.TaxIdentificationNumber);
            builder.Property(i => i.InvoiceCurrency);
            builder.Property(i => i.TaxAmount).HasPrecision(36, 18);
            builder.Property(i => i.TotalAmount).HasPrecision(36, 18);
            builder.Property(i => i.PaidAmount).HasPrecision(36, 18);
            builder.Property(i => i.Commissiosn).HasPrecision(36, 18);
            builder.Property(i => i.DueAmount).HasPrecision(36, 18);
            builder.Property(i => i.PaymentLink);
            builder.Property(i => i.Status);
            builder.Property(i => i.CreatedDate).HasColumnType("DateTime2(7)");
            builder.Property(i => i.CreatedBy);
            builder.Property(i => i.ModifiedDate).HasColumnType("DateTime2(7)");
            builder.Property(i => i.ModifiedBy);
            builder.Property(i => i.IsCryptoTransfer);
            builder.Property(i => i.InvoiceState);
            builder.Property(i => i.TotalDiscount);
            builder.Property(i => i.Remarks);
            builder.Property(i => i.InvoiceType);
            builder.Property(i => i.PaymentShortLink);

            builder.HasOne(p => p.CustomerWallet).WithMany(b => b.Invoices).HasForeignKey(b => b.CustomerWalletId);
            builder.HasOne(p => p.CustomerEntity).WithMany(b => b.InvoiceEntities).HasForeignKey(b => b.CustomerId);
            //builder.HasOne(p => p.MerchantEntity).WithMany(b => b.InvoiceEntities).HasForeignKey(b => b.MerchantId);

        }
    }
}
