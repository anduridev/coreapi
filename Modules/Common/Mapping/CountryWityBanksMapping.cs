using Core.API.Modules.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.API.Modules.Common.Mapping
{
    public class CountryWityBanksMapping :IEntityTypeConfiguration <CountryWityBanksEntity>
    {
        public void Configure(EntityTypeBuilder<CountryWityBanksEntity> builder)
        {
            builder.ToTable("BankProviders", "Master");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.Provider);
            builder.Property(x => x.Country);
            builder.Property(x => x.Status);
            builder.Property(x => x.BankName);
            builder.Property(x => x.BranchName);
            builder.Property(x => x.MestaBankCode);
            builder.Property(x => x.EasyLinkBankCode);
            builder.Property(x => x.MestaBranchCode);
            builder.Property(x => x.EasyLinkBranchCode);
            builder.Property(x => x.CreatedDate);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.ModifiedDate);
            builder.Property(x => x.ModifiedBy);
        }
    }
}
