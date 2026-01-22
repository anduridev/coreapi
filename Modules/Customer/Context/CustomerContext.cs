using Core.API.Modules.Customer.Entities;
using Core.API.Modules.Customer.Mapings;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;
using NeoBankContainers.Services.Core.API.Modules.Customer.Mapings;
using NeoBankContainers.Services.Core.API.Modules.Customer.Mapping;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.Context
{
    public class CustomerContext : DbContext
    {
        public CustomerContext(DbContextOptions<CustomerContext> options) : base(options)
        {

        }
        public DbSet<CustomerEntity> CustomerEntities { get; set; }
        public DbSet<AspNetUsersEntity> AspNetUsersEntities { get; set; }
        public DbSet<CustomerWalletMasterEntity> customerWalletMasterEntities { get; set; }
        public DbSet<CustomerWallet> CustomerWallets { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<StatusHistory> statusHistories { get; set; }
        public DbSet<NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities.CasesEntity> caseEntity { get; set; }
        public DbSet<TeamInvitesEntity> TeamInvitesEntities { get; set; }
        public DbSet<CommissionsMasterEntity> CommissionsMasterEntities { get; set; }
        public DbSet<CustomerSecurityEntity> customerSecurityEntities { get; set; }
        public DbSet<AddressEntity> AddressEntities { get; set; }
        public DbSet<RolesEntity> RolesEntities { get; set; }
        public DbSet<AspNetUserClaimsEntity> AspNetUserClaimsEntities { get; set; }
        public DbSet<MlmProductsEntities> MlmProductsEntities { get; set; }
        public DbSet<WalletConfigurationsEntity> WalletConfigurationsEntities { get; set; }
     //   public DbSet<MerchantEntity> MerchantEntities { get; set; }
        public DbSet<Web3CallBackLogsEntity> web3CallBackLogsEntities { get; set; }
        public DbSet<ActivityEntities> activityEntities { get; set; }
        public DbSet<ConfigurationEntity> configurationEntities { get; set; }
        public DbSet<CountryEntity> countryEntities { get; set; }
        public DbSet<TownEntity> townEntities { get; set; }
        public DbSet<CustomerIdTypesEntity> customerIdTypesEntities { get; set; }
        public DbSet<NeoBankContainers.Services.Core.API.Modules.Customer.Entities.UserProfileEntity> userProfileEntities { get; set; }
        public DbSet<CompanyInformation> CompanyInformation { get; set; }
        public DbSet<CompanyBeneficiaries> companyBeneficiaries { get; set; }
        public DbSet<UniversityDetails> universityDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new AspNetUsersEntityMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMasterEntityMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new StatusHistoryMapping());
            modelBuilder.ApplyConfiguration(new NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings.CasesMapping());
            modelBuilder.ApplyConfiguration(new TeamInvitesMapping());
            modelBuilder.ApplyConfiguration(new CommissionsMasterMappings());
            modelBuilder.ApplyConfiguration(new CustomerSecurityMapping());
            modelBuilder.ApplyConfiguration(new AddressMapping());
            modelBuilder.ApplyConfiguration(new RolesMapping());
            modelBuilder.ApplyConfiguration(new AspNetUserClaimsMapping());
            modelBuilder.ApplyConfiguration(new MlmProductsMapping());
            modelBuilder.ApplyConfiguration(new WalletConfigurationsMapping());
            modelBuilder.ApplyConfiguration(new Web3CallBackLogsMapping());
            modelBuilder.ApplyConfiguration(new ActivityMappings());
            modelBuilder.ApplyConfiguration(new ConfigurationMappings());
            modelBuilder.ApplyConfiguration(new CountryMapping());
            modelBuilder.ApplyConfiguration(new TownMapping());
            modelBuilder.ApplyConfiguration(new CustomerIdTypesMapping());
            modelBuilder.ApplyConfiguration(new UserProfileMapping());
            modelBuilder.ApplyConfiguration(new CompanyInformationMapping());
            modelBuilder.ApplyConfiguration(new CompanyBeneficiariesMapping());
            modelBuilder.ApplyConfiguration(new UniversityDetailsMapping());

        }
    }
}
