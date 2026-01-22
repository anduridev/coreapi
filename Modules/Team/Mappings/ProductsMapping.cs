using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeoBankContainers.Services.Core.API.Modules.Team.Entites;
using System.Reflection.Emit;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Mapping
{
    public class ProductsMapping : IEntityTypeConfiguration<ProductsEntity>
    {
        public void Configure(EntityTypeBuilder<ProductsEntity> builder)
        {
            builder.ToTable("Products", "Master");

            builder.Property(c => c.Id).IsRequired();
            builder.Property(c => c.Type);
            builder.Property(c => c.Provider);
            builder.Property(c => c.Name);
            builder.Property(c => c.Code);
            builder.Property(c => c.ColorCode);
            builder.Property(c => c.AppName);
            builder.Property(c => c.Network);
            builder.Property(c => c.Note);

            builder.Property(c => c.FreightFee).HasPrecision(36, 18);

            builder.Property(c => c.CreatedDate);
            builder.Property(c => c.ModifiedDate);
            builder.Property(c => c.Status);

            builder.Property(c => c.ReviewTime);
            builder.Property(c => c.IsAllowMultipleCards);
            builder.Property(c => c.Remarks);
            builder.Property(c => c.State);
            builder.Property(c => c.SourceDeduction);
            builder.Property(c => c.decimals);
            builder.Property(c => c.chainId);
            builder.Property(c => c.hexId);
            builder.Property(c => c.Platforms);
            builder.Property(c => c.RecOrder);
            builder.Property(c => c.KycRequiredWhileApplyCard);
            builder.Property(c => c.EnvelopeNoRequired);
            builder.Property(c => c.BeneficiaryName);
            builder.Property(c => c.AccountNumber);
            builder.Property(c => c.RoutingNumber);
            builder.Property(c => c.ReferenceNo);
            builder.Property(c => c.Address);
            builder.Property(c => c.Country);
            builder.Property(c => c.Assoc);
            builder.Property(c => c.ConsumptionMethod);
            builder.Property(c => c.SwiftRouteBICNumber);
            builder.Property(c => c.IsDummyAddress);
            builder.Property(c => c.NeedSignforFreezeCard);
            builder.Property(c => c.CardSetPinAmountFee);
            builder.Property(c => c.CardSetPinNote);
            builder.Property(c => c.IsAutoSend);
            builder.Property(c => c.IsEnvelopeVerfiy);
            builder.Property(c => c.ApplicableFor);
            builder.Property(c => c.KycNote);
            builder.Property(c => c.KycRequirements);
            builder.Property(c => c.AdditionalDocforActiveCard);
            builder.Property(c => c.ApplicableOperations);
            builder.Property(c => c.SetPinRequiredDocs);
            builder.Property(c => c.Bin);
            builder.Property(c => c.ProviderId);
            builder.Property(c => c.CardType);
            builder.Property(c => c.CurrencyType);
            builder.Property(c => c.CoinNetworkId);
            builder.Property(c => c.PrimaryCurrency);
            builder.Property(c => c.DfnsCoinNetwork);
            builder.Property(c => c.SupportedActions);
            builder.Property(c => c.SharedFeatures);
            builder.Property(c => c.TransactionAdditionalFields);
            builder.Property(c => c.BankFiatAccountId);
            builder.Property(c => c.SupportedActions)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(s => s.Trim())
                          .ToList());
            builder.Property(c => c.SharedFeatures)
                .HasConversion(
                    x => string.Join(',', x),
                    x => x.Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(s => s.Trim())
                          .ToList());
            builder.Property(c => c.IsFreeCard);
        }
    }
}
