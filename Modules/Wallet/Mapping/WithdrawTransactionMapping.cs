using Core.API.Modules.Wallet.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Wallet.Mapping
{
    public class WithdrawTransactionMapping : IEntityTypeConfiguration<WithdrawTransactions>
    {
        public void Configure(EntityTypeBuilder<WithdrawTransactions> builder)
        {
            builder.ToTable("WithdrawTransactions", "Finance");

            builder.HasKey(wt => wt.Id);

            builder.Property(wt => wt.Id).IsRequired();

            builder.Property(wt => wt.CustomerId);

            builder.Property(wt => wt.TransactionId);

            builder.Property(wt => wt.PayLoad);

            builder.Property(wt => wt.CreatedDate);

            builder.Property(wt => wt.CreatedBy);

            builder.Property(wt => wt.ModifiedBy);

            builder.Property(wt => wt.ModifiedDate);

            builder.Property(wt => wt.Status);
        }
    }


}
