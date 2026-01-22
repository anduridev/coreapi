//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Microsoft.EntityFrameworkCore;
//using Core.API.Modules.Memberships.Entities;


//namespace Core.API.Modules.Memberships.Mapping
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
