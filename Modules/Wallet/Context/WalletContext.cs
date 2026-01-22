//using Core.API.Entities;
//using Core.API.Entities;
using Core.API.Modules.Wallet.Entites;
using Core.API.Modules.Wallet.Mapping;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Entites;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Mapping;

namespace NeoBankContainers.Services.Core.API.Modules.Wallet.Context
{
    public class WalletContext : DbContext
    {
        public WalletContext(DbContextOptions<WalletContext> options) : base(options)
        {
        }

        #region Used

        public DbSet<CustomerWalletMasterEntity> customerWalletMasters { get; set; }
        public DbSet<CustomerWalletEntity> customerWalletEntities { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<CustomerEntity> customerEntities { get; set; }
        public DbSet<AddressEntity> addressEntities { get; set; }
        public DbSet<UserProfileEntity> userProfileEntities { get; set; }
        public DbSet<CustomerIdTypesEntity> CustomerIdTypesEntities { get; set; }
        public DbSet<CustomerCardsOperationsEntity> CustomerCardsOperationsEntities { get; set; }
        public DbSet<TransactionEntity> transactionEntities { get; set; }
        public DbSet<PayeeAccountEntity> PayeeAccountEntities { get; set; }
        public DbSet<CountryEntity> countryEntities { get; set; }
        public DbSet<TownEntity> townEntities { get; set; }
        public DbSet<Import.Entities.ImportDetailsEntities> ImportDetails { get; set; }
        public DbSet<ProductPairsEntity> productPairsEntities { get; set; }
        public DbSet<CommissionEntities> commissionEntities { get; set; }
        public DbSet<ExchangeFiatAccountsEntity> exchangeFiatAccountsEntities { get; set; }
        public DbSet<ExchangeApiRatesEntity> ExchangeApiRatesEntities { get; set; }
        public DbSet<CustomersSecurityEntity> customersSecurityEntities { get; set; }
        public DbSet<ActivityEntitiy> ActivityEntities { get; set; }
        public DbSet<CasesEntity> caseEntity { get; set; }
        public DbSet<CaseAssignaersEntity> caseAssignaersEntities { get; set; }
        public DbSet<PayeeAccountsDetailsEntity> payeeAccountsDetailsEntities { get; set; }

        public DbSet<LoyaltyLedgerEntity> loyaltyLedgerEntities { get; set; }
        public DbSet<LoyaltyAccountEntity> loyaltyAccountEntities { get; set; }
        public DbSet<LoyaltyWallet> loyaltyWallets { get; set; }
        public DbSet<FiatSweepingEntity> fiatSweepingEntities { get; set; }
        public DbSet<WithdrawTransactions> WithdrawTransactions { get; set; }

        public DbSet<OccupationsEntity> occupationsEntities { get; set; }
        public DbSet<ProviderCustomersEntity> providerCustomersEntities { get; set; }

        public DbSet<CryptoSweepingEntity> cryptoSweepingEntities { get; set; }
        public DbSet<WalletConfigurationsEntity> walletConfigurationsEntities { get; set; }
        public DbSet<ProviderKeyEntity> providerKeyEntities { get; set; }



        public DbSet<ProviderBalanceEntity> providerBalanceEntities { get; set; }
        #endregion Used



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Used

            modelBuilder.ApplyConfiguration(new CustomerWalletMasterMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new AddressMapping());
            modelBuilder.ApplyConfiguration(new UserProfileMapping());
            modelBuilder.ApplyConfiguration(new CustomerIdTypesMapping());
            modelBuilder.ApplyConfiguration(new CustomerCardsOperationsMapping());
            modelBuilder.ApplyConfiguration(new TransactionMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountMapping());
            modelBuilder.ApplyConfiguration(new CountryMapping());
            modelBuilder.ApplyConfiguration(new TownMapping());
            modelBuilder.ApplyConfiguration(new Import.Mappings.ImportDetailsMappings());
            modelBuilder.ApplyConfiguration(new ProductPairsMappings());
            modelBuilder.ApplyConfiguration(new CommissionMappings());
            modelBuilder.ApplyConfiguration(new ExchangeFiatAccountsMapping());
            modelBuilder.ApplyConfiguration(new ExchangeApiRatesMapping());
            modelBuilder.ApplyConfiguration(new CustomersSecurityMappings());
            modelBuilder.ApplyConfiguration(new ActivityMappings());
            modelBuilder.ApplyConfiguration(new CaseMapping());
            modelBuilder.ApplyConfiguration(new CaseAssignersMapping());
            modelBuilder.ApplyConfiguration(new LoyaltyLedgerMapping());
            modelBuilder.ApplyConfiguration(new LoyaltyAccountMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsDetailsMappings());
            modelBuilder.ApplyConfiguration(new LoyaltyWalletMappping());
            modelBuilder.ApplyConfiguration(new FiatSweepingMapping());
            modelBuilder.ApplyConfiguration(new WithdrawTransactionMapping());

            modelBuilder.ApplyConfiguration(new OccupationsMapping());
            modelBuilder.ApplyConfiguration(new ProviderCustomersMapping());
            modelBuilder.ApplyConfiguration(new WalletConfigurationsMapping());
            modelBuilder.ApplyConfiguration(new WalletConfigurationsMapping());
            modelBuilder.ApplyConfiguration(new cryptoSweepingMapping());
            modelBuilder.ApplyConfiguration(new ProviderKeyMapping());

            modelBuilder.ApplyConfiguration(new ProviderBalanceMaping());
            modelBuilder.ApplyConfiguration(new ProviderKeyMapping());
            #endregion Used


        }
    }
}