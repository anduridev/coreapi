using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;
using Nethereum.ABI.Util;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class TownMapping : IEntityTypeConfiguration<TownEntity>
    {
        public void Configure(EntityTypeBuilder<TownEntity> builder)
        {
            builder.ToTable("Towns", "Common");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.CountryId);
            builder.Property(c => c.TownRefId);
            builder.Property(c => c.City);
            builder.Property(c => c.Town);
            builder.Property(c => c.State);


            builder.HasOne(p => p.CountryEntity).WithMany(b => b.TownEntities).HasForeignKey(b => b.CountryId);
        }
    }
}
