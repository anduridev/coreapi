using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping
{
    public class CustomerIdTypeMapping : IEntityTypeConfiguration<CustomerIdTypesEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerIdTypesEntity> builder)
        {
            builder.ToTable("CustomerIdTypes", "Kyc");

            builder.Property(ci => ci.Id).IsRequired();
            builder.Property(ci => ci.UserId);
            builder.Property(ci => ci.IdType);
            builder.Property(ci => ci.IdNumber);
            builder.Property(ci => ci.Url);
            builder.Property(ci => ci.ImageId);
            builder.Property(ci => ci.Recorder);
            builder.Property(ci => ci.ProfilePicFront);
            builder.Property(ci => ci.ProfilePicBack);
            builder.Property(ci => ci.Signature);
            builder.Property(ci => ci.DocExpiryDate);
            builder.Property(ci => ci.ProfileImage);
            builder.Property(ci => ci.BackDocImage);
            builder.Property(ci => ci.HandHoldCardImage);
            builder.Property(ci => ci.Biometric);
            builder.Property(ci => ci.IsDefault);
            builder.Property(ci => ci.ProductId);
            builder.Property(ci => ci.ProductType);
            builder.Property(ci => ci.DocUploadedDate);
            builder.Property(ci => ci.DocIssueDate);
        }
    }
}
