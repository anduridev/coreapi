
using Core.API.Modules.Security.Entities;
using Core.API.Modules.Security.Mappings;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.Security.Entities;
using NeoBankContainers.Services.Core.API.Modules.Security.Mappings;
using NeoBankContainers.Services.Core.API.Security.Entities;
using NeoBankContainers.Services.Core.API.Security.Mappings;

namespace NeoBankContainers.Services.Core.API.Security.Context
{
    public class SecurityQuestionsContext : DbContext
    {

        public SecurityQuestionsContext(DbContextOptions<SecurityQuestionsContext> options) : base(options)
        {

        }
        #region Used Entities
        public DbSet<CustomerEntity> customerEntities { get; set; }
        public DbSet<CustomerSecurityEntity> CustomerSecurityEntities { get; set; }
        public DbSet<RolePermissionEntity> rolePermissionEntities { get; set; }
        public DbSet<RoleEntity> roleEntities { get; set; }        
        public DbSet<AspNetUsers> AspNetUsers { get; set; }       
        public DbSet<GridMetaDataEntity> GridMetaDataEntities { get; set; }
        public DbSet<ConfigurationEntity> configurationEntities { get; set; }
        #endregion Used Entities



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Used Mappings
            modelBuilder.ApplyConfiguration(new CustomerMapping());
            modelBuilder.ApplyConfiguration(new CustomerSecurityMapping());
            modelBuilder.ApplyConfiguration(new RolePermissionMapping());
            modelBuilder.ApplyConfiguration(new RoleMapping());           
            modelBuilder.ApplyConfiguration(new AspNetUsersMapping());            
            modelBuilder.ApplyConfiguration(new GridMetaDataMapping());
            modelBuilder.ApplyConfiguration(new ConfigurationMappings());
            #endregion


        }

    }
}