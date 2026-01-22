using Core.API.Modules.Transaction.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Transaction.Mapping
{
    public class RegMetadataMapping : IEntityTypeConfiguration<RegMetadataEntity>
    {
        public void Configure(EntityTypeBuilder<RegMetadataEntity> builder)
        {
            builder.ToTable("RegMetadata", "Common");
            builder.Property(e => e.Id).HasColumnName("Id").IsRequired();
            builder.Property(e => e.DocId).HasColumnName("DocId");
            builder.Property(e => e.DocType).HasColumnName("DocType");
            builder.Property(e => e.AddressorHash).HasColumnName("AddressorHash").HasMaxLength(100);
            builder.Property(e => e.ProviderId).HasColumnName("ProviderId");
            builder.Property(e => e.Provider).HasColumnName("Provider");
            builder.Property(e => e.State).HasColumnName("State").HasMaxLength(50);
            builder.Property(e => e.ResponseJson).HasColumnName("ResponseJson").HasColumnType("nvarchar(max)");
            builder.Property(e => e.CreatedBy).HasColumnName("CreatedBy").HasMaxLength(100);
            builder.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            builder.Property(e => e.ModifiedBy).HasColumnName("ModifiedBy").HasMaxLength(100);
            builder.Property(e => e.ModifiedDate).HasColumnName("ModifiedDate");
            builder.Property(e => e.Riskscore).HasColumnName("Riskscore").HasPrecision(36, 18);
            builder.Property(e => e.PdfReport).HasColumnName("PdfReport");
        }

    }
}
