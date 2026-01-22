//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

//namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
//{
//    public class MerchantMappings : IEntityTypeConfiguration<MerchantEntity>
//    {
//        public void Configure(EntityTypeBuilder<MerchantEntity> builder)
//        {
//            builder.ToTable("Merchants", "Master");

//            builder.Property(c => c.Id).IsRequired();
//            builder.Property(c => c.CustomerId);
//        }
//    }
//}
