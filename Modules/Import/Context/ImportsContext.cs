using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Import.Entities;
using NeoBankContainers.Services.Core.API.Modules.Import.Mappings;


namespace NeoBankContainers.Services.Core.API.Modules.Import.Context
{
    public class ImportsContext : DbContext
    {

        public ImportsContext(DbContextOptions<ImportsContext> options) : base(options)
        {

        }
        #region Used Entities
        public DbSet<ImportEntities> importEntities { get; set; }
        public DbSet<ImportDetailsEntities> importDetailsEntities { get; set; }       
        public DbSet<AspNetUsersEntity> AspNetUsersEntities { get; set; }
        public DbSet<ProductsEntity> productsEntities { get; set; }
        public DbSet<Wallet.Entites.CountryEntity> countries { get; set; } 
        public DbSet<Wallet.Entites.TownEntity> towns { get; set; }
        #endregion Used Entities

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Used Mappings
            modelBuilder.ApplyConfiguration(new ImportMappings());
            modelBuilder.ApplyConfiguration(new ImportDetailsMappings());          
            modelBuilder.ApplyConfiguration(new AspNetUsersEntityMapping());
            modelBuilder.ApplyConfiguration(new Wallet.Mapping.CountryMapping());
            modelBuilder.ApplyConfiguration(new Wallet.Mapping.TownMapping());
            modelBuilder.ApplyConfiguration(new ProductsMapping());
            #endregion Used Mappings

        }
    }
}
