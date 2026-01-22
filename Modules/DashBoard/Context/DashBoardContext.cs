using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Entities;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Mappings;

namespace NeoBankContainers.Services.Core.API.Modules.DashBoard.Context
{
    public class DashBoardContext : DbContext
    {
        public DashBoardContext(DbContextOptions<DashBoardContext> options) : base(options) 
        { 
        }        
        public DbSet<CustomerWallet> CustomerWallets { get; set; }
        public DbSet<TransactionEntity> transactionEntities { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<CustomerWalletMasterEntity> CustomerWalletMasterEntities { get; set; }
        public DbSet<LiveBaseGraphEntity> LiveBaseGraphEntities { get; set; }
        public DbSet<CryptoExchangeApiRatesEntity> CryptoExchangeApiRatesEntities { get; set; }
        public DbSet<CustomerEntity> CustomerEntities { get; set; }
        public DbSet<InvoiceEntity> InvoiceEntities { get; set; }
        public DbSet<InvoiceDetailsEntity> invoiceDetailsEntities { get; set; }
        public DbSet<TemplateEntity> templateEntities { get; set; }
        public DbSet<ExchangeApiRatesEntity> ExchangeApiRatesEntities { get; set; }
        public DbSet<ProductPairsEntity> productPairsEntities { get; set; }
        public DbSet<MarketDataEntity> marketDataEntities { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CustomerWalletMapping());
            modelBuilder.ApplyConfiguration(new TransactionMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            modelBuilder.ApplyConfiguration(new CustomerWalletMasterMapping());
            modelBuilder.ApplyConfiguration(new LiveBaseGraphMapping());
            modelBuilder.ApplyConfiguration(new CryptoExchangeApiRatesMapping());
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new InvoiceMapping());
            modelBuilder.ApplyConfiguration(new InvoiceDetailsMapping());
            modelBuilder.ApplyConfiguration(new TemplateMappings());
            modelBuilder.ApplyConfiguration(new ExchangeApiRatesMapping());
            modelBuilder.ApplyConfiguration(new ProductPairsMappings());
            modelBuilder.ApplyConfiguration(new MarketDataMapping());
        }
    }
}