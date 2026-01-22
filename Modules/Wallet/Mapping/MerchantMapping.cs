//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Microsoft.EntityFrameworkCore;
//using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

//namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
//{
//    public class MerchantMapping : IEntityTypeConfiguration<MerchantEntity>
//    {
//        public void Configure(EntityTypeBuilder<MerchantEntity> builder)
//        {
//            builder.ToTable("Merchants", "Master");

//            builder.Property(c => c.Id).IsRequired();
//            builder.Property(c => c.CustomerId);
//            builder.Property(c => c.Name);
//            builder.Property(c => c.Status);
//            builder.Property(c => c.CreatedDate);
//            builder.Property(c => c.CreatedBy);
//            builder.Property(c => c.ModifiedBy);
//            builder.Property(c => c.ModifiedDate);
//        }
//    }
//}
