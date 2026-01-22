using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class ProviderKeyMapping : IEntityTypeConfiguration<ProviderKeyEntity>
    {
        public void Configure(EntityTypeBuilder<ProviderKeyEntity> builder)
        {
            builder.ToTable("ProviderKeys", "Master");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PublicKey);
            builder.Property(x => x.PrivateKey);
            builder.Property(x => x.ApiKey);
            builder.Property(x => x.Kid);
            builder.Property(x => x.Status);
            builder.Property(x => x.CreatedBy);
            builder.Property(x => x.ModifiedBy);
            builder.Property(x => x.CreationTime);
            builder.Property(x => x.Provider);

        }
    }

}
