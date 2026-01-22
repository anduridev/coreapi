using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping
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



            builder.Property(ci => ci.FirstName);
            builder.Property(ci => ci.LastName);
            builder.Property(ci => ci.Email);
            builder.Property(ci => ci.ProductId);
            builder.Property(ci => ci.ProductType);
            builder.Property(ci => ci.IsDefault);
            builder.Property(ci => ci.MobileNumber);
            builder.Property(ci => ci.MobileCode);
            builder.Property(ci => ci.TypeId);
            builder.Property(ci => ci.Country);
            builder.Property(ci => ci.Line1);
            builder.Property(ci => ci.Line2);
            builder.Property(ci => ci.City);
            builder.Property(ci => ci.State);
            builder.Property(ci => ci.PostalCode);
            builder.Property(ci => ci.Country);
        }
    }
}
