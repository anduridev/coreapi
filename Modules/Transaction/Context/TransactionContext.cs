using Core.API.Modules.Transaction.Entites;
using Core.API.Modules.Transaction.Mapping;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Entites;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping;

namespace NeoBankContainers.Services.Core.API.Modules.Transaction.Context
{
    public class TransactionContext : DbContext
    {
        public TransactionContext(DbContextOptions<TransactionContext> options) : base(options)
        {

        }
        public DbSet<TransactionEntity> transactionEntities { get; set; }
        public DbSet<CustomerWallet> customerWallets { get; set; }
        public DbSet<CustomerWalletMaster> customerWalletMasters { get; set; }
        public DbSet<CustomerEntity> customerEntities { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<PayeeAccountsEntity> payeeAccounts { get; set; }
        //public DbSet<MerchantEntity> merchantEntities { get; set; }
        public DbSet<CryptoSweepingEntity> cryptoSweepingEntities { get; set; }        
        public DbSet<BatchPayment> BatchPayments { get; set; }        
        public DbSet<CommissionsMasterEntity> commissionMasterEntities { get; set; }
        public DbSet<CustomerSecurityEntity> customerSecurityEntities { get; set; }
        public DbSet<CommissionEntities> CommissionEntities { get; set; }
        public DbSet<ActivityEntitiy> ActivityEntities { get; set; }
        public DbSet<RegMetadataEntity> RegMetadataEntities { get; set; }
        public DbSet<PayeeAccountsDetailsEntity> payeeAccountsDetailsEntities { get; set; }
        public DbSet<InvoiceEntity> InvoiceEntities { get; set; }
        public DbSet<ExchangeFiatAccountEntity> ExchangeFiatAccountEntities { get; set; }
        public DbSet<ProductPairsEntity> ProductPairsEntities { get; set; }
        public DbSet<TenantConfigurationEntity> TenantConfigurationEntities { get; set; }
        public DbSet<FiatSweepingEntity> fiatSweepingEntities { get; set; }
        public DbSet<WalletConfigurationsEntity> WalletConfigurationsEntities { get; set; }

        public DbSet<FundsReversalEntity> fundsReversalEntities { get; set; }


        public DbSet<ProviderKeyEntity> providerKeyEntities { get; set; }
        public DbSet<CustomerIdTypesEntity> customerIdTypes { get; set; }
        public DbSet<CountryEntity> countryEntities { get; set; }
        public DbSet<AddressEntity> addressEntities { get; set; }
        public DbSet<ProviderCustomerEntity> providerCustomerEntities { get; set; }
        public DbSet<ProviderBalanceEntity> providerBalances { get; set; }
        public DbSet<ActivationCodesEntity> activationCodesEntities { get; set; }
        public DbSet<MerchantTransactionEntity> merchantTransactionEntities { get; set; }
        public DbSet<ExchangeApiRatesEntity> ExchangeApiRatesEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new TransactionMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new CustomerMasterMapping());
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsMapping());
            //modelBuilder.ApplyConfiguration(new MerchantMappings());
            modelBuilder.ApplyConfiguration(new CryptoSweepingMapping());
            modelBuilder.ApplyConfiguration(new BatchPaymentMapping());
            modelBuilder.ApplyConfiguration(new CommissionsMasterMappings());
            modelBuilder.ApplyConfiguration(new CustomerSecurityMapping());
            modelBuilder.ApplyConfiguration(new CommissionMappings());
            modelBuilder.ApplyConfiguration(new ActivityMappings());
            modelBuilder.ApplyConfiguration(new RegMetadataMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsDetailsMappings());
            modelBuilder.ApplyConfiguration(new InvoiceMapping());
            modelBuilder.ApplyConfiguration(new ExchangeFiatAccountMapping());
            modelBuilder.ApplyConfiguration(new ProductPairsMappings());
            modelBuilder.ApplyConfiguration(new TenanatConfigurationMapping());

            modelBuilder.ApplyConfiguration(new TenanatConfigurationMapping());
            modelBuilder.ApplyConfiguration(new FiatSweepingMapping());
            modelBuilder.ApplyConfiguration(new WalletConfigurationsMapping());
            modelBuilder.ApplyConfiguration( new FundsReversalMapping());

            modelBuilder.ApplyConfiguration( new ProviderKeyMapping());
            modelBuilder.ApplyConfiguration( new CustomerIdTypesMapping());
            modelBuilder.ApplyConfiguration( new CountryMapping());
            modelBuilder.ApplyConfiguration( new AddressMapping());

            modelBuilder.ApplyConfiguration(new ProviderCustomerMapping());
            modelBuilder.ApplyConfiguration(new ProviderKeyMapping());
            modelBuilder.ApplyConfiguration(new ProviderBalancesMapping());
            modelBuilder.ApplyConfiguration(new ActivationCodesMap());
            modelBuilder.ApplyConfiguration(new MerchantTransactionEntityMap());
            modelBuilder.ApplyConfiguration(new ExchangeApiRatesMapping());

        }
    }
}
