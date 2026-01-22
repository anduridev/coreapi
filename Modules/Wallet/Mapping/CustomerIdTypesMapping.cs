using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping
{
    public class CustomerIdTypesMapping : IEntityTypeConfiguration<CustomerIdTypesEntity>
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
            builder.Property(ci => ci.Biometric);
            builder.Property(ci => ci.ProfileImage);
            builder.Property(ci => ci.BackDocImage);
            builder.Property(ci => ci.HandHoldCardImage);




            builder.Property(ci => ci.Occupation);
            builder.Property(ci => ci.AnnualSalary).HasPrecision(36, 18);
            builder.Property(ci => ci.AccountPurpose);
            builder.Property(ci => ci.ExpectedMonthlyVolume).HasPrecision(36, 18);
        }
    }
}
