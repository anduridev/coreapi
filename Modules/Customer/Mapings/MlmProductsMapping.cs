using Core.API.Modules.Customer.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Customer.Mapings
{
    public class MlmProductsMapping : IEntityTypeConfiguration<MlmProductsEntities>
    {
        public void Configure(EntityTypeBuilder<MlmProductsEntities> builder)
        {
            builder.ToTable("MLMProducts", "Master");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CommissionsMasterId);
            builder.Property(c => c.MemberShip);
            builder.Property(c => c.Name);
            builder.Property(c => c.Code);
            builder.Property(c => c.Logo);
            builder.Property(c => c.ActualPrice);
            builder.Property(c => c.CurrentPrice);
            builder.Property(c => c.Discount);
            builder.Property(c => c.PVPoints);
            builder.Property(c => c.Status);
            builder.Property(c => c.RecOrder);
            builder.Property(c => c.Note);
            builder.Property(c => c.UserCreated);
            builder.Property(c => c.CreatedDate).IsRequired();
            builder.Property(c => c.ModifiedBy);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.CurrencyCode);
            builder.Property(c => c.CurrencySymbol);
            builder.Property(c => c.IsPublished);
            builder.Property(c => c.Category);
            builder.Property(c => c.Description);
            builder.Property(c => c.TotalStock);
            builder.Property(c => c.AvailableStock);
            builder.Property(c => c.CountryRestrictions);
        }
    }
}
