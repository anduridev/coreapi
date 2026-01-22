using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
{
    public class InvoiceDetailsMapping : IEntityTypeConfiguration<InvoiceDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<InvoiceDetailsEntity> builder)
        {
            builder.ToTable("InvoiceDetails", "Master");

            builder.HasKey(id => id.Id);

            builder.Property(id => id.Id).IsRequired();
            builder.Property(id => id.InvoiceId).IsRequired();
            builder.Property(id => id.ItemName).IsRequired(); // No length restriction
            builder.Property(id => id.Quantity).IsRequired();
            builder.Property(id => id.UnitPrice).HasPrecision(36, 18);
            builder.Property(id => id.Discount).HasPrecision(36, 18);
            builder.Property(id => id.Tax).HasPrecision(36, 18);
            builder.Property(id => id.Amount).HasPrecision(36, 18);
            builder.Property(id => id.CreatedDate).HasColumnType("DateTime2(7)");
            builder.Property(id => id.CreatedBy); // No length restriction
            builder.Property(id => id.ModifiedDate).HasColumnType("DateTime2(7)");
            builder.Property(id => id.ModifiedBy); // No length restriction
            builder.Property(id => id.Status);
            builder.Property(id => id.TaxPercentage).HasPrecision(36, 18);
            builder.Property(id => id.DiscountPercentage).HasPrecision(36, 18);

            builder.HasOne(p => p.Invoices).WithMany(b => b.InvoiceDetails).HasForeignKey(b => b.InvoiceId);           
        }
    }
}