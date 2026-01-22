using Core.API.Modules.Team.Entities;
using Core.API.Modules.Team.Mappings;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Team.Entites;
using NeoBankContainers.Services.Core.API.Modules.Team.Entities;
using NeoBankContainers.Services.Core.API.Modules.Team.Mapping;
using NeoBankContainers.Services.Core.API.Modules.Team.Mappings;

namespace NeoBankContainers.Services.Core.API.Modules.Team.Context
{
    public class TeamContext : DbContext
    {
        public TeamContext(DbContextOptions<TeamContext> options) : base(options)
        {

        }
        public DbSet<TeamInvitesEntity> TeamInvitesEntities { get; set; }
        public DbSet<CustomerEntity> CustomerEntities { get; set; }
        public DbSet<AspNetUsersEntity> AspNetUsersEntities { get; set; }
        public DbSet<CustomerWallet> CustomerWalletEntities { get; set; }
        public DbSet<AspNetUserClaimsEntity> AspNetUserClaimsEntities { get; set; }

        public DbSet<TransactionsEntity> TransactionsEntities { get; set; }
       
        public DbSet<ExchangeApiRatesEntity> ExchangeApiRatesEntities { get; set; }
        public DbSet<PayeeAccountsEntity> payeeAccountsEntities { get; set; }
        public DbSet<CustomerCardsOperationsEntity> customerCardsOperationsEntities { get; set; }
        public DbSet<UserProfileEntity> UserProfilesEntities { get; set; }
        public DbSet<CustomerIdTypesEntity> CustomerIdTypesEntities { get; set; }
        public DbSet<CustomerSecurityEntity> CustomerSecurityEntities { get; set; }
        public DbSet<RolesEntity> RolesEntities { get; set; }
        public DbSet<CommissionsMasterEntity> CommissionsMasterEntities { get; set; }
        public DbSet<CountryEntity> countryEntities { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<CommissionEntities> commissionEntities { get; set; }
        public DbSet<CustomerWalletMasterEntity> customerWalletMasterEntities { get; set; }
        public DbSet<UniversityDetailsEntity> universityDetailsEntities { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new TeamInvitesMapping());
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());      
            modelBuilder.ApplyConfiguration(new TransactionsMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsMapping());
            modelBuilder.ApplyConfiguration(new UserProfileMapping());
            modelBuilder.ApplyConfiguration(new CustomerIdTypeMapping());
            modelBuilder.ApplyConfiguration(new ExchangeApiRatesMapping());
            modelBuilder.ApplyConfiguration(new CustomerCardsOperationsMapping());
            modelBuilder.ApplyConfiguration(new AspNetUsersMapping());
            modelBuilder.ApplyConfiguration(new AspNetUserClaimsMapping());
            modelBuilder.ApplyConfiguration(new CustomerSecurityMapping());
            modelBuilder.ApplyConfiguration(new RolesMapping());
            modelBuilder.ApplyConfiguration(new CommissionsMasterMaping());
            modelBuilder.ApplyConfiguration(new CountryMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new CommissionMappings());
            modelBuilder.ApplyConfiguration(new CustomerWalletMasterMapping());
            modelBuilder.ApplyConfiguration(new UniversityDetailMapping());
        }
    }
}
