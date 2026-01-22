using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Mapings
{
    public class CustomerIdTypesMapping : IEntityTypeConfiguration<CustomerIdTypesEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerIdTypesEntity> builder)
        {
            builder.ToTable("CustomerIdTypes", "kyc");
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.UserId);
            builder.Property(x => x.IdType);
            builder.Property(x => x.IdNumber);
            builder.Property(x => x.Url);
            builder.Property(x => x.ProfilePicFront);
            builder.Property(x => x.ProfilePicBack);
            builder.Property(x => x.Signature);
            builder.Property(x => x.ImageId);
            builder.Property(x => x.Recorder);
            builder.HasOne(x => x.UserProfile)
                .WithMany(x => x.CustomerIdTypes)
                .HasForeignKey(x => x.UserId);
        }
    }
}
