using Core.API.Modules.Common.Entities;
using Core.API.Modules.Common.Mapping;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Common.Entities;
using NeoBankContainers.Services.Core.API.Modules.Common.Mapping;
using System.Collections.Generic;

namespace NeoBankContainers.Services.Core.API.Modules.Common.Context
{
    public class CommonContext : DbContext
    {
        public CommonContext(DbContextOptions<CommonContext> options) : base(options)
        {

        }

        #region Used
        public DbSet<CustomerEntity> CustomerEntities { get; set; }      
        public DbSet<AddressEntity> AddressEntities { get; set; }      
        public DbSet<CustomerWallet> CustomerWalletEntities { get; set; }
        public DbSet<CustomerWalletMasterEntity> CustomerWalletMasterEntities { get; set; }
        public DbSet<JsonListEntity> configurationsListEntities { get; set; }      
        public DbSet<NotificationEntity> NotificationEntities { get; set; }
        public DbSet<UserTokenEntity> UserTokenEntities { get; set; }
        public DbSet<AuditLogEntity> auditLogEntities { get; set; }
        public DbSet<PayeeEntity> payeeEntities { get; set; }
        public DbSet<StateChangeEntity> StateChangeEntity { get; set; }
        public DbSet<ReportWorkSpaceDetail> reportWorkSpaceDetails { get; set; }
        public DbSet<ReportWorkSpace> reportWorkSpaces { get; set; }
        public DbSet<SelfSignedEntity> selfSignedEntities { get; set; }
        public DbSet<CoinNetworksEntity> coinNetworksEntities { get; set; }      
        public DbSet<NotesEntity> notesEntities { get; set; }
        public DbSet<CountryEntity> CountryEntity { get; set; }
        public DbSet<TownEntity> TownEntity { get; set; }
        public DbSet<CasesEntity> casesEntities { get; set; }      
        public DbSet<RolesEntity> RolesEntities { get; set; }      
        public DbSet<NotesCustomerEntity> notesCustomerEntities { get; set; }      
        public DbSet<WalletConfigurations> walletConfigurations { get; set; }      
        public DbSet<CasesTemplateEntities> casesTemplateEntities { get; set; }
        public DbSet<DocRepositoryEntity> DocRepositoryEntities { get; set; }
        public DbSet<CommonFaqsEntity> CommonFaqsEntities { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<ProductPairsEntity> productPairsEntities { get; set; }
        public DbSet<NeoBankContainers.Services.Core.API.Modules.Transaction.Entites.TransactionEntity> TransactionEntities { get; set; }
        public DbSet<CallBackLogsEntity> CallBackLogsEntities { get; set; }
        public DbSet<PayeeAccountsDetailsEntity> payeeAccountsDetailsEntities { get; set; }
        public DbSet<CountryWityBanksEntity> countryWityBanksEntities { get; set; }

        public DbSet<TenantConfiguration> TenantConfigurations { get; set; }

        public DbSet<MobileVersionsEntity> mobileVersionsEntities { get; set; }
        public DbSet<TemplateEntity> templateEntities { get; set; }
        public DbSet<FiatSweepingEntity> fiatSweepingEntities { get; set; }
        public DbSet<ProviderBalancesEntity> providerBalancesEntities { get; set; }
        #endregion Used

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Used

            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new AddressMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMasterEntityMapping());
            modelBuilder.ApplyConfiguration(new JsonListMapping());
            modelBuilder.ApplyConfiguration(new NotificationMapping());
            modelBuilder.ApplyConfiguration(new UserTokenMapping());
            modelBuilder.ApplyConfiguration(new AuditLogMapping());
            modelBuilder.ApplyConfiguration(new PayeeMapping());
            modelBuilder.ApplyConfiguration(new StateChangeMapping());
            modelBuilder.ApplyConfiguration(new ReportWorkSpaceDetailConfiguration());
            modelBuilder.ApplyConfiguration(new ReportWorkSpaceConfiguration());
            modelBuilder.ApplyConfiguration(new SelfSignedMapping());
            modelBuilder.ApplyConfiguration(new CoinNetworksMapping());
            modelBuilder.ApplyConfiguration(new NoteMappings());
            modelBuilder.ApplyConfiguration(new CountryMapping());
            modelBuilder.ApplyConfiguration(new TownMapping());
            modelBuilder.ApplyConfiguration(new CasesMapping());
            modelBuilder.ApplyConfiguration(new RolesMapping());
            modelBuilder.ApplyConfiguration(new NoteCustomerMapping());
            modelBuilder.ApplyConfiguration(new WalletConfigurationsMapping());
            modelBuilder.ApplyConfiguration(new CaseTemplateMapping());
            modelBuilder.ApplyConfiguration(new DocRepositoryMapping());
            modelBuilder.ApplyConfiguration(new CommonFaqsMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new ProductPairsMappings());
            modelBuilder.ApplyConfiguration(new NeoBankContainers.Services.Core.API.Modules.Transaction.Mapping.TransactionMapping());
            modelBuilder.ApplyConfiguration(new CallBackLogsMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsDetailsMappings());
            modelBuilder.ApplyConfiguration(new CountryWityBanksMapping());
            modelBuilder.ApplyConfiguration(new TenantConfigurationMapping());
            modelBuilder.ApplyConfiguration(new MobileVersionsMapping());
            modelBuilder.ApplyConfiguration(new TemplateEntityMapping());
            modelBuilder.ApplyConfiguration(new FiatSweepingMapping());
            modelBuilder.ApplyConfiguration(new ProviderBalancesMapping());
            #endregion Used

        }
    }
}