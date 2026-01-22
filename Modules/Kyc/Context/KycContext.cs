using Core.API.Entities;
using Core.API.Models;
using Core.API.Modules.Kyc.Entites;
using Core.API.Modules.Kyc.Entities;
using Core.API.Modules.Kyc.Mapping;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Customer.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entites;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Entities;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Mapings;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Mapping;

namespace NeoBankContainers.Services.Core.API.Modules.Kyc.Context
{
    public class KycContext : DbContext
    {
        public KycContext(DbContextOptions<KycContext> options) : base(options)
        {
        }

        #region Used

        public DbSet<CustomerEntity> membershipEntities { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<CompanyBeneficiaries> CompanyBeneficiaries { get; set; }
        public DbSet<CustomerIdTypesEntity> CustomerIdTypesEntities { get; set; }
        public DbSet<AddressEntity> AddressEntities { get; set; }
        public DbSet<KycLevelEntity> KYCLevelEntities { get; set; }
        public DbSet<CompanyInformation> CompanyInformation { get; set; }
        public DbSet<StatusHistory> statusHistories { get; set; }
        public DbSet<CommissionsMasterEntity> CommissionsMasters { get; set; }
        public DbSet<CountryEntity> countryEntities { get; set; }
        public DbSet<TownEntity> townEntities { get; set; }
        public DbSet<CustomerWalletEntity> CustomerWalletEntities { get; set; }
        public DbSet<AspNetUsersEntity> AspNetUsersEntities { get; set; }
        public DbSet<AspNetUserClaimsEntity> AspNetUserClaimsEntities { get; set; }
        public DbSet<TransactionEntity> TransactionEntities { get; set; }
        public DbSet<PayeeEntity> payeeEntities { get; set; }
        public DbSet<PayeeAccountsDetailsEntity> payeeAccountsEntities { get; set; }
        public DbSet<RegMetadataEntity> RegMetadataEntities { get; set; }
        public DbSet<CryptoSweepingEntity> cryptoSweepingEntities { get; set; }
        public DbSet<CustomerWalletMaster> customerWalletMasters { get; set; }

        public DbSet<MetadataEntity> metadataEntities { get; set; }
        public DbSet<TenantConfigurationEntity> TenantConfigurationEntities { get; set; }
        public DbSet<WalletConfigurationsEntity> WalletConfigurations { get; set; }
        public DbSet<ProductsEntity> ProductsEntities { get; set; }
        public DbSet<ProviderCustomersEntity> providerCustomers { get; set; }
        public DbSet<CommissionEntities> commissionEntities { get; set; }

        #endregion Used


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Used

            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new UserProfileMapping());
            modelBuilder.ApplyConfiguration(new CompanyBeneficiariesMapping());
            modelBuilder.ApplyConfiguration(new CustomerIdTypeMapping());
            modelBuilder.ApplyConfiguration(new AddressMapping());
            modelBuilder.ApplyConfiguration(new KycLevelMappings());
            modelBuilder.ApplyConfiguration(new CompanyInformationMapping());
            modelBuilder.ApplyConfiguration(new StatusHistoryMapping());
            modelBuilder.ApplyConfiguration(new CommissionsMasterMaping());
            modelBuilder.ApplyConfiguration(new CountryMapping());
            modelBuilder.ApplyConfiguration(new TownMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new AspNetUsersEntityMapping());
            modelBuilder.ApplyConfiguration(new AspNetUserClaimsMapping());
            modelBuilder.ApplyConfiguration(new TransactionMapping());
            modelBuilder.ApplyConfiguration(new PayeeMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsDetailsMappings());
            modelBuilder.ApplyConfiguration(new RegMetadataMapping());
            modelBuilder.ApplyConfiguration(new CryptoSweepingMapping());
            modelBuilder.ApplyConfiguration(new CustomerMasterMapping());
            modelBuilder.ApplyConfiguration(new MetadataMapping());
            modelBuilder.ApplyConfiguration(new TenanatConfigurationMapping());
            modelBuilder.ApplyConfiguration(new WalletConfigurationsMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new ProviderCustomersMapping());
            modelBuilder.ApplyConfiguration(new CommissionMappings());

            #endregion Used


        }
    }
}