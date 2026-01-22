using Core.API.Modules.Memberships.Entities;
using Core.API.Modules.Memberships.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Core.API.Modules.Memberships.Context
{
    public class MembershipsContext : DbContext
    {
        public MembershipsContext(DbContextOptions<MembershipsContext> options) : base(options)
        {

        }

        public DbSet<CommissionsMasterEntity> commissionsMasterEntities { get; set; }
        public DbSet<CustomerEntity> CustomerEntities { get; set; }
        public DbSet<CommissionEntity> CommissionEntities { get; set; }
        public DbSet<ProductsEntity> ProductsEntities { get; set; }
        public DbSet<CustomerWalletEntity> CustomerWalletEntites { get; set; }
        public DbSet<ExchangeApiRatesEntity> ExchangeApiRatesEntities { get; set; }
        public DbSet<ProductPairsEntity> ProductPairsEntities { get; set; }
        public DbSet<CustomerWalletMasterEntity> CustomerWalletMasterEntities { get; set; }
        public DbSet<TransactionEntity> TransactionEntities { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CommissionsMasterMappings());
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new CommissionMappings());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new ExchangeApiRatesMapping());
            modelBuilder.ApplyConfiguration(new ProductPairsMappings());
            modelBuilder.ApplyConfiguration(new ProductPairsMappings());
            modelBuilder.ApplyConfiguration(new CustomerWalletMasterMapping());
            modelBuilder.ApplyConfiguration(new TransactionMapping());
        }
    }
}
