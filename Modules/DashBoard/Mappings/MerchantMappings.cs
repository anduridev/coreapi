//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;

//namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings
//{
//    public class MerchantMappings : IEntityTypeConfiguration<MerchantEntity>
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
//            builder.Property(c => c.AppName);
//            builder.Property(c => c.IsDefault);
//        }
//    }
//}