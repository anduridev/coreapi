using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class CountryMapping : IEntityTypeConfiguration<CountryEntity>
    {
        public void Configure(EntityTypeBuilder<CountryEntity> builder)
        {
            builder.ToTable("Countries", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Name);
            builder.Property(c => c.Nationality);
            builder.Property(c => c.MobileCode);
            builder.Property(c => c.IsoTwo);
            builder.Property(c => c.IsoThree);
            builder.Property(c => c.IsoNumber);
            builder.Property(c => c.CountryRefId);
            builder.Property(c => c.Status);
        }
    }
}
