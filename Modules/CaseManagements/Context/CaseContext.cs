using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Entities;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Mappings;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using System.Collections.Generic;
using Microsoft.PowerBI.Api;
using Core.API.Modules.CaseManagements.Entities;
using Core.API.Modules.CaseManagements.Mappings;

namespace NeoBankContainers.Services.Core.API.Modules.CaseManagements.Context
{
    public class CaseContext : DbContext
    {
        public CaseContext(DbContextOptions<CaseContext> options) : base(options)
        {
        }

        public DbSet<CasesTemplateEntities> CasesTemplateEntities { get; set; }
        public DbSet<DocRepositoryEntity> DocRepositoryEntities { get; set; }
        public DbSet<CustomerEntity> customerEntities { get; set; }
        public DbSet<CasesEntity> caseEntity { get; set; }
        public DbSet<CaseDetailsEntity> caseDetailsEntity { get; set; }
        public DbSet<CaseNotificationsEntity> caseNotificationsEntities { get; set; }
        public DbSet<AutoNumberEntity> autoNumberEntities { get; set; }
        public DbSet<CaseAssignaersEntity> caseAssignaersEntities { get; set; }

        public DbSet<CaseRepliesEntity> CaseReplies { get; set; }
        public DbSet<JsonListEntity> jsonListEntities { get; set; }

        public DbSet<ControlCodeEntity> ControlCodes { get; set; }
        public DbSet<ControlCodeCategoryEntity> controlCodeCategoryEntities { get; set; }

        public DbSet<PayeeAccountsEntity> payeeAccountsEntities { get; set; }

        public DbSet<TransactionEntity> transactionEntities { get; set; }

        public DbSet<RolesEntity> RolesEntities { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CustomerEntityMapping());
            modelBuilder.ApplyConfiguration(new DocRepositoryMapping());
            modelBuilder.ApplyConfiguration(new CaseMapping());
            modelBuilder.ApplyConfiguration(new CaseTemplateMapping());
            modelBuilder.ApplyConfiguration(new CaseDetailsMapping());
            modelBuilder.ApplyConfiguration(new CaseNotificationsMapping());
            modelBuilder.ApplyConfiguration(new AutoNumberMapping());
            modelBuilder.ApplyConfiguration(new CaseAssignersMapping());
            modelBuilder.ApplyConfiguration(new CaseRepliesMapping());
            modelBuilder.ApplyConfiguration(new JsonListMapping());
            modelBuilder.ApplyConfiguration(new ControlCodeMapping());
            modelBuilder.ApplyConfiguration(new ControlCodeCategoryMapping());
            modelBuilder.ApplyConfiguration(new PayeeAccountsMapping());
            modelBuilder.ApplyConfiguration(new TransactionMapping());
            modelBuilder.ApplyConfiguration(new RolesMapping());
        }
    }
}