using Core.API.Modules.Memberships.AppilicationService;
using NeoBankContainers.Services.Core.API.CardsModule.Security.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Common.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Customer.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Import.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Kyc.AppilicationService;
using NeoBankContainers.Services.Core.API.Modules.Team.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Transaction.ApplicationSerivce;
using NeoBankContainers.Services.Core.API.Modules.Wallet.AppicationService;
using Serilog;
using System.Security.Claims;
using Yellowblock.OtherParties;

namespace Core.API.Utils
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddIntegrationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Logging
            services.AddSingleton(Log.Logger);

            // Application Insights (Telemetry for monitoring)
            services.AddApplicationInsightsTelemetry(options =>
            {
                options.ConnectionString = configuration["ApplicationInsights:ConnectionString"];
            });


            // Claims & HttpContext Access
            services.AddTransient<ClaimsPrincipal>(s =>
            {
                var user = s.GetService<IHttpContextAccessor>()?.HttpContext?.User;
                return user ?? new ClaimsPrincipal(new ClaimsIdentity());
            });


            services.AddHttpContextAccessor();

            // Registering various Application Services



            services.AddTransient<ICustomerApplicationService, CustomerApplicationService>();
            services.AddTransient<ICommonApplicationService, CommonApplicationService>();
            services.AddTransient<ICaseApplicationService, CaseApplicationService>();
            services.AddTransient<IDashBoardApplicationService, DashBoardApplicationService>();
            services.AddScoped<IProviderService, ProviderApplicationService>();
            services.AddScoped<ICustodianService, CustodianApplicationService>();
            services.AddScoped<IPaymentProviderService, PaymentProviderApplicationService>();
            services.AddScoped<ITeamApplicationService, TeamApplicationService>();
            services.AddScoped<ISecurityApplicationService, SecurityApplicationService>();
            services.AddScoped<IKycAppilicationService, KycAppilicationService>();
            services.AddScoped<ITransactionApplicationService, TransactionApplicationService>();
            services.AddScoped<IWalletApplicationService, WalletApplicationService>();
            services.AddScoped<IMembershipsApplicationService, MembershipsApplicationService>();
            services.AddScoped<IImportService, ImportService>();
            services.AddScoped<IRedisCacheManager, RedisCacheManager>();

            return services;
        }
    }
}