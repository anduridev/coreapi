using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Wallet.Mapping
{
    public class OccupationsMapping : IEntityTypeConfiguration<OccupationsEntity>
    {
        public void Configure(EntityTypeBuilder<OccupationsEntity> builder)
        {
            builder.ToTable("Occupations", "Common");


            builder.Property(o => o.Id).IsRequired();
            builder.Property(o => o.Name);
            builder.Property(o => o.Code);
            builder.Property(o => o.ProviderId);
            builder.Property(o => o.Status);
        }
    }
}
