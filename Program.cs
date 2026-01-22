using AspNetCoreRateLimit;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Core.API.Modules.AML.Services;
using Core.API.Modules.Memberships.Context;
using Core.API.Utils;
using CorrelationId;
using CorrelationId.DependencyInjection;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Context;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.Context;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Context;
using NeoBankContainers.Services.Core.API.Modules.Import.Context;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Context;
using NeoBankContainers.Services.Core.API.Modules.Team.Context;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Context;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;
using NeoBankContainers.Services.Core.API.Security.Context;
using OfficeOpenXml;
using Serilog;
using Serilog.Sinks.ApplicationInsights.TelemetryConverters;
using StackExchange.Redis;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Extensions;

namespace NeoBankContainers.Services.Core.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;

            // Load Configuration
            builder.Services.AddIntegrationServices(configuration);
            InitializeCommonConnection(configuration);


            //Load Context
            builder.Services.AddDbContextFactory<CaseContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<CommonContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<CustomerContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<DashBoardContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<ImportsContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<KycContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<SecurityQuestionsContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<TeamContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<TransactionContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<WalletContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            builder.Services.AddDbContextFactory<MembershipsContext>(options => options.UseSqlServer(CommonConnection.DBConnection));
            
            builder.Services.AddSingleton<ITokenClaimDecryptor, TokenClaimDecryptor>();
            builder.Services.AddTransient<IClaimsTransformation, DecryptingClaimsTransformation>();
            builder.Services.AddTransient<IRiskscoreService, AmlService>();
            // Set Excel License
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;


            builder.Services.AddHttpContextAccessor();
            builder.Services.AddDefaultCorrelationId(options =>
            {
                options.RequestHeader = "X-Correlation-ID";
                options.ResponseHeader = "X-Correlation-ID";
                options.EnforceHeader = false;
                options.IncludeInResponse = true;
                options.UpdateTraceIdentifier = true;
                options.AddToLoggingScope = true;
                // options.CorrelationIdGenerator = true;
                options.CorrelationIdGenerator = () =>
                {
                    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                    var random = new Random();
                    return new string(Enumerable.Repeat(chars, 10)
                        .Select(s => s[random.Next(s.Length)]).ToArray());
                };
            });
            builder.Services.AddSingleton<ITelemetryInitializer, CustomOperationIdTelemetryInitializer>();
            builder.Services.AddHealthChecks()
          .AddCheck("self", () => HealthCheckResult.Healthy("Service is running."));

            //FOR CORE RELATIONALID
            Serilog.Debugging.SelfLog.Enable(msg =>
            {
                Console.WriteLine("SERILOG CONFIG ERROR >>> " + msg);
            });

            Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .WriteTo.ApplicationInsights(builder.Services.BuildServiceProvider().GetRequiredService<TelemetryConfiguration>(), TelemetryConverter.Traces)
        .WriteTo.ApplicationInsights(
                new TelemetryConfiguration
                {
                    InstrumentationKey = configuration["ApplicationInsights:InstrumentationKey"]
                },
                new TraceTelemetryConverter())
            .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog();
            builder.Host.UseSerilog();



            // Dependency Injection
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Host.ConfigureContainer<ContainerBuilder>(container =>
            {
                // Instead of `Populate`, register dependencies manually
                container.RegisterInstance(configuration).As<IConfiguration>().SingleInstance();
            });


            // Configure Application Insights
            builder.Services.AddApplicationInsightsTelemetry(options =>
            {
                options.ConnectionString = configuration["ApplicationInsights:InstrumentationKey"];
            });


            // Configure IIS Support
            builder.Services.Configure<IISOptions>(options =>
            {
                options.AutomaticAuthentication = true;
            });

            builder.Services.AddControllers()

        // *** START: Configure API Behavior Options ***
        .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>(); // Or specific logger
                var problemDetailsFactory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();

                // Create ProblemDetails instance consistent with your GlobalExceptionHandler
                var validationProblemDetails = problemDetailsFactory.CreateValidationProblemDetails(
                    context.HttpContext,
                    context.ModelState,
                    statusCode: StatusCodes.Status400BadRequest // Or 422 Unprocessable Entity
                                                                // You can optionally customize Title, Type, Detail here if needed
                                                                // title: "One or more validation errors occurred.",
                                                                // type: "urn:your-domain:validation-error" // Match your handler's type
                    );

                // Add TraceId for consistency
                validationProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                // Log the validation errors (optional, but good practice)
                // Using structured logging is better here if possible
                var errorsAsString = JsonSerializer.Serialize(validationProblemDetails.Errors);
                logger.LogWarning("Model validation failed for request {Path}: {ValidationErrors}",
                    context.HttpContext.Request.Path, errorsAsString);

                // Return a BadRequestObjectResult (or UnprocessableEntityObjectResult for 422)
                // This implicitly uses application/problem+json content type
                return new BadRequestObjectResult(validationProblemDetails)
                {
                    ContentTypes = { "application/problem+json" } // Ensure correct content type
                };


            };
        });
            // *** END: Configure API Behavior Options ***

            builder.Services.AddExceptionHandler<HttpGlobalExceptionFilter>();

            bool isRatelimit = RateLimit(builder, configuration);


            // Role Based Authentication
            RBAS(builder, configuration);
            // Redis Cache
            var redisConnectionString = CommonConnection.RedisConnection;

            if (!string.IsNullOrEmpty(redisConnectionString))
            {
                builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
                {
                    var redisConfig = ConfigurationOptions.Parse(redisConnectionString);
                    redisConfig.AbortOnConnectFail = false;
                    return ConnectionMultiplexer.Connect(redisConfig);
                });

                builder.Services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnectionString;
                });
            }



            // Rate Limiting
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
            builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
            builder.Services.AddInMemoryRateLimiting();
            builder.Services.AddSingleton(Log.Logger);
            //zendex
            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
            builder.Services.AddScoped<ICaseApplicationService, CaseApplicationService>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:3000", "https://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });


            builder.Services.AddAuthorization();

            // Swagger Setup
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "arthapay.api", Version = "v1" });

                // Add Security Definition (JWT Bearer Token)
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer <your_token>'",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer"
                });
                c.CustomSchemaIds(type => type.FullName); //Aavoid duplicate Schema

                // Apply Security Requirement to All Endpoints
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
            });
            builder.Services.AddMemoryCache();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
            });

            // Build Application
            var app = builder.Build();
            app.UseCors("AllowAll");
            app.UseCors("AllowFrontend");

            app.Use(async (context, next) =>
            {
                var correlationId = context.TraceIdentifier;

                // Start a new Activity with custom TraceId
                var activity = new Activity("Incoming Request");
                activity.SetIdFormat(ActivityIdFormat.W3C);

                // Force the 10-char correlation ID as traceId by encoding to 16-byte format (AI requires this)
                var paddedCorrelationId = correlationId.PadRight(32, '0'); // 32-char hex = 16 bytes
                var validHexId = Convert.ToHexString(System.Text.Encoding.UTF8.GetBytes(paddedCorrelationId.Substring(0, 16))).Substring(0, 32).ToLower();

                activity.SetParentId($"|{validHexId}.");
                activity.Start();

                await next();

                activity.Stop();
            });

            // Exception Handling
            app.UseExceptionHandler(_ => { });

            app.UseStatusCodePages(async statusCodeContext =>
            {
                // Check if the response doesn't already have a body (e.g., from UseExceptionHandler)
                // This prevents overwriting ProblemDetails from your GlobalExceptionHandler
                var response = statusCodeContext.HttpContext.Response;
                if (response.HasStarted || response.ContentLength.HasValue && response.ContentLength > 0)
                {
                    return; // Body already written, do nothing
                }

                var statusCode = response.StatusCode;
                var request = statusCodeContext.HttpContext.Request;

                // Handle specific status codes you want to format as ProblemDetails
                // Add more cases as needed (e.g., 401, 403 if not handled elsewhere)
                if (statusCode == StatusCodes.Status405MethodNotAllowed ||
                    statusCode == StatusCodes.Status404NotFound || statusCode == StatusCodes.Status401Unauthorized || statusCode == StatusCodes.Status403Forbidden) // Optional: Handle 404s for non-existent routes
                                                                                                                                                                    // that didn't cause a NotFoundException
                {
                    response.ContentType = "application/problem+json";

                    var problemDetailsFactory = statusCodeContext.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
                    ProblemDetails problemDetails;

                    if (statusCode == StatusCodes.Status405MethodNotAllowed)
                    {
                        problemDetails = problemDetailsFactory.CreateProblemDetails(
                           statusCodeContext.HttpContext,
                           statusCode: statusCode,
                           title: "Method Not Allowed",
                           type: "https://tools.ietf.org/html/rfc7231#section-6.5.5", // RFC spec for 405
                           detail: $"The request method '{request.Method}' is not supported for the resource '{request.Path}'."
                       );
                    }
                    else if (statusCode == StatusCodes.Status404NotFound) // Handle 404 Not Found (for routes that don't exist at all)
                    {
                        problemDetails = problemDetailsFactory.CreateProblemDetails(
                           statusCodeContext.HttpContext,
                           statusCode: statusCode,
                           title: "Not Found",
                           type: "https://tools.ietf.org/html/rfc7231#section-6.5.4", // RFC spec for 404
                           detail: $"The requested resource at '{request.Path}' was not found."
                       );
                    }
                    else if (statusCode == StatusCodes.Status401Unauthorized) // Handle 404 Not Found (for routes that don't exist at all)
                    {
                        problemDetails = problemDetailsFactory.CreateProblemDetails(
                           statusCodeContext.HttpContext,
                           statusCode: statusCode,
                           title: "Un Authrized",
                           type: "https://tools.ietf.org/html/rfc7231#section-6.5.4", // RFC spec for 404
                           detail: $"The requested resource at '{request.Path}' was not Accessable."
                       );
                    }
                    else
                    {
                        problemDetails = problemDetailsFactory.CreateProblemDetails(
                           statusCodeContext.HttpContext,
                           statusCode: statusCode,
                           title: "Forbidden",
                           type: "https://tools.ietf.org/html/rfc7231#section-6.5.4", // RFC spec for 404
                           detail: $"The requested resource at '{request.Path}' was not Accessable."
                       );
                    }
                    // Add TraceId for consistency
                    problemDetails.Extensions["traceId"] = statusCodeContext.HttpContext.TraceIdentifier;

                    // Log the event
                    var logger = statusCodeContext.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>(); // Or a specific logger category
                    logger.LogWarning("Request to {Path} with method {Method} resulted in HTTP {StatusCode}. Returning ProblemDetails.",
                        request.Path, request.Method, statusCode);

                    // Write the ProblemDetails response
                    // Use System.Text.Json for serialization consistency if needed elsewhere, WriteAsJsonAsync is convenient
                    await response.WriteAsJsonAsync(problemDetails, options: new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase // Match your other responses
                    },
                        contentType: "application/problem+json"); // Explicitly set content type here too
                }
                // You can add 'else if' blocks for other status codes (e.g., 401, 403) if they aren't
                // being handled by throwing specific exceptions or by authentication middleware.
            });



            app.UseCorrelationId();              //  set correlation ID early
            app.UseSerilogRequestLogging();



            if (isRatelimit)
            {
                app.UseRateLimiter();            //set rate Limit
            }
            // Security Headers
            app.Use(async (context, next) =>
            {
                context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains; preload";
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                await next();
            });

            // Order Fix: UseRouting must come first
            app.UseRouting();
            app.MapHealthChecks("/health");

            app.UseCors("CorsPolicy");


            app.UseAuthentication();
            app.UseAuthorization();

            // Swagger
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "core.api");
                c.RoutePrefix = string.Empty; // Ensures Swagger loads at root
            });

            app.MapControllers();
            app.Run();

        }



        private static bool RateLimit(WebApplicationBuilder builder, ConfigurationManager configuration)
        {
            var permitLimit = Convert.ToInt32(configuration["RateLimit:PermitLimit"]);
            var timeWindow = Convert.ToDouble(configuration["RateLimit:TimeWindow"]);
            var isRatelimit = Convert.ToBoolean(configuration["RateLimit:Enabled"]);
            if (isRatelimit)
            {
                builder.Services.AddRateLimiter(options =>
                {
                    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                    {
                        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: ipAddress,
                            factory: _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = permitLimit,
                                Window = TimeSpan.FromMinutes(timeWindow)
                            });
                    });
                    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                });
            }

            return isRatelimit;
        }

        private static void RBAS(WebApplicationBuilder builder, ConfigurationManager configuration)
        {
            var identityType = configuration["IdentityType"];

            if (identityType != null && identityType.ToLower() == "identity")
            {
                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.Authority = configuration["IdentityUrl"];
                    options.RequireHttpsMetadata = false; // Change to true in Production
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        RoleClaimType = ClaimTypes.Role,
                        ValidateAudience = false
                    };
                });
            }
            else if (identityType != null && identityType.ToLower() == "auth0")
            {
                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.Authority = configuration["Authority"];
                    options.Audience = configuration["Aut0_audience"];
                    options.RequireHttpsMetadata = false; // Change to true in Production
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        // ... standard validations ...
                        RoleClaimType = ClaimTypes.Role // Still need to tell ASP.NET Core what claim type represents roles
                    };
                });
            }
            else if (identityType != null && identityType.ToLower() == "web3")
            {
                var secretKey = CommonConnection.TokenEncryptkey;
                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                }).AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = "https://devweb3core.artha.work/",

                        ValidateAudience = true,
                        ValidAudience = "https://devmlmweb3.artha.work/",

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

                        ValidateLifetime = true,
                        RoleClaimType = ClaimTypes.Role
                    };
                });
            }
        }

        static void InitializeCommonConnection(IConfiguration config)
        {
            var clientId = config["ClientId"];
            var clientSecret = config["ClientSecret"];

            string GetConfig(string key) => config.GetValue<string>(key) ?? throw new InvalidOperationException($"Missing {key} in configuration");

            CommonConnection.DBConnection = KeyVaultService.GetSecret(clientId, clientSecret, config["Vault:Url"]);
            CommonConnection.TokenEncryptkey = KeyVaultService.GetSecret(clientId, clientSecret, config["tokenencryptkey"]);
            CommonConnection.ClientHashId = config["ClientHashId"];
            CommonConnection.Env = config["Env"];
            CommonConnection.BaseCurrency = config["BaseCurrency"];
            CommonConnection.AdminApprovals = config["ApprovalProcess"];
            CommonConnection.NotificationURL = config["NotificationURL"];
            CommonConnection.DocApprovedURL = config["DocApprovedURL"];
            CommonConnection.IdentityType = config["IdentityType"];
            CommonConnection.IntegrationURL = config["IntegrationURL"];
            CommonConnection.CardProviderBaseUrl = config["CardProviderBaseUrl"];
            CommonConnection.CardBaseUrl = config["CardBaseUrl"];
            CommonConnection.MestaProviderBaseUrl = config["MestaProviderBaseUrl"];


            EnvConfiguration.GetENVConfiguration.config = EnvConfiguration.SetENVConfiguration(CommonConnection.DBConnection);
            CommonConnection.RegistrationProcess = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.RegistrationProcess).Select(c => c.ValueorJson).FirstOrDefault();

            CommonConnection.AdminTransactionApprovals = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "TransactionApproval").Select(c => c.ValueorJson).FirstOrDefault();

            CommonConnection.SecretKey = KeyVaultService.GetSecret(config["ClientId"], config["ClientSecret"], config["SecretKey:Url"]);

            CommonConnection.IsCardProvider = Convert.ToBoolean(config["IsCardProvider"]);



            EnvConfiguration.GetENVConfiguration.Providers = EnvConfiguration.SetENVProviderConfiguration(CommonConnection.DBConnection);

            CommonConnection.IsMestaProvider = (EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "MestaProvider" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault());

            CommonConnection.IsCoolingPeriod = (EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "IsCoolingPeriod" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault());
            CommonConnection.IsDefaultCardProvider = (EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "IsDefaultCardProvider" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault());

            CommonConnection.CustomerStatus = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "CustomerStatus" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.TransactionMinimumFee = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "MinimumTransactionFee" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.NotificationsEnabled = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "Notifications" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.StorageAccount = KeyVaultService.GetSecret(config.GetSection("ClientId").Value, config.GetSection("ClientSecret").Value, config.GetSection("StorageAccount:ConnectionStrings").Value);
            CommonConnection.ContainerName = config.GetSection("StorageAccount:ContainerName").Value;
            CommonConnection.NotificationsEnabled = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "Notifications" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.ExchangeTicker = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "ExchangeTicker" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.CompanyConfiguration = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "CompanyConfiguration" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.AdminApprovals = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "ApprovalProcess" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.AutoSweep = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "AutoSweep" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.MerchantBalance = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name.ToLower() == "cardsmerchantbalance" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();



            CommonConnection.Aut0_Connection = config.GetSection("Aut0_Connection").Value;
            CommonConnection.Authority = config.GetSection("Authority").Value;
            CommonConnection.Aut0_Client_id = config.GetSection("Aut0_Client_id").Value;
            CommonConnection.Aut0_Mobile_Client_id = config.GetSection("Aut0_Mobile_Client_id").Value;
            CommonConnection.Aut0_client_secret = config.GetSection("Aut0_client_secret").Value;
            CommonConnection.Aut0_token_Client_id = config.GetSection("Aut0_token_Client_id").Value;
            CommonConnection.Aut0_token_client_secret = config.GetSection("Aut0_token_client_secret").Value;
            CommonConnection.Aut0_token_audience = config.GetSection("Aut0_token_audience").Value;
            CommonConnection.Aut0_grant_type = config.GetSection("Aut0_grant_type").Value;
            CommonConnection.Aut0_audience = config.GetSection("Aut0_audience").Value;
            CommonConnection.Aut0_scope = config.GetSection("Aut0_scope").Value;
            CommonConnection.ProviderBaseUrl = config.GetSection("ProviderBaseUrl").Value;
            CommonConnection.FireBaseKey = config.GetSection("firebaseserverKey").Value;

            CommonConnection.Public_Key = config["Public_Key"];
            CommonConnection.Private_Key = config["Private_Key"];
            CommonConnection.CustomerToken = config["CustomerToken"];


            CommonConnection.ServiceBusConnectionString = config["LoyaltyAzureTopic:ServiceBusConnectionString"];
            CommonConnection.LoyaltyTopicName = config["LoyaltyAzureTopic:LoyaltyTopicName"];


            CommonConnection.AuthenticationType = config["powerbi:AuthenticationType"];
            CommonConnection.AuthorityUrl = config["powerbi:AuthorityUrl"];
            CommonConnection.ResourceUrl = config["powerbi:ResourceUrl"];
            CommonConnection.ApplicationId = config["powerbi:ApplicationId"];
            CommonConnection.ApiUrl = config["powerbi:ApiUrl"];
            CommonConnection.PBUsername = config["powerbi:pbiUsername"];
            CommonConnection.PBClientSecret = config["powerbi:applicationSecret"];
            CommonConnection.PBPassword = KeyVaultService.GetSecret(config["ClientId"], config["ClientSecret"], config["powerbi:pbiPassword"]);

            CommonConnection.ApplicationName = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "Application Name" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.LoyaltyProgram = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "LoyaltyProgram" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.Public_Key = config["Public_Key"];
            CommonConnection.Private_Key = config["Private_Key"];
            CommonConnection.CustomerToken = config["CustomerToken"];
            CommonConnection.Provider = config["Provider"];



            CommonConnection.IsTronEngerySweep = Convert.ToBoolean(config["IsTronEngerySweep"]);
            CommonConnection.CardAdminApproval = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "CardAdminApproval" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.ActivityURL = config.GetSection("ActivityLog:LogUrl").Value;

            CommonConnection.SUMSUB_APP_TOKEN = KeyVaultService.GetSecret(clientId, clientSecret, GetConfig("SUMSUB_APP_TOKEN"));
            CommonConnection.SUMSUB_SECRET_KEY = KeyVaultService.GetSecret(clientId, clientSecret, GetConfig("SUMSUB_SECRET_KEY"));

            CommonConnection.SUMSUB_TEST_BASE_URL = "https://api.sumsub.com";
            CommonConnection.IsAMLEnabled = Convert.ToBoolean(config.GetSection("IsAMLEnabled").Value);
            CommonConnection.RiskScore = Convert.ToDecimal(config.GetSection("RiskScore").Value);
            CommonConnection.ExchangaPayAPIURL = config["ExchangaPayAPIURL"];
            CommonConnection.IntegrationURL = config["IntegrationURL"];
            CommonConnection.SubUrl = config["SubUrl"];
            CommonConnection.IsCacheEnable = config["Redis:IsEnable"];
            CommonConnection.XPConversionAmount = Convert.ToDecimal(config.GetSection("XPConversionAmount").Value);

            CommonConnection.IsFileScannerEnabled = (config.GetSection("ClamAV:IsFileScannerEnabled").Value);
            CommonConnection.MembershipSettings = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "MembershipSettings" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.IsPhoneNumberUnique = Convert.ToBoolean(config.GetSection("IsPhoneNumberUnique").Value);
            CommonConnection.RedisConnection = KeyVaultService.GetSecret(clientId, clientSecret, config["Redis:ConnectionString"]);
            CommonConnection.TimerConfigurations = EnvConfiguration.GetENVConfiguration.config.Where(a => a.Name == "TimerConfigurations" && a.Status == true).Select(a => a.ValueorJson).FirstOrDefault();
            CommonConnection.IsSandbox = config["IsSandbox"];
            CommonConnection.AppName = config["AppName"];
            CommonConnection.IsExchange = config["IsExchange"];
            CommonConnection.IsExchangeEnable = config["IsExchangeEnable"];
            var enabledProviders = config.GetSection("PayeeProviders:EnabledProviders").Get<List<string>>() ?? new List<string>();
            CommonConnection.PayeeProviders = string.Join(",", enabledProviders);
            CommonConnection.AccountSid = KeyVaultService.GetSecret(clientId, clientSecret, config["AccountSid"]);
            CommonConnection.AuthToken = KeyVaultService.GetSecret(clientId, clientSecret, config["AuthToken"]);
            CommonConnection.ServiceId = KeyVaultService.GetSecret(clientId, clientSecret, config["ServiceId"]);

            CommonConnection.SendGridAccountSId = KeyVaultService.GetSecret(clientId, clientSecret, config["AccountSid"]);
            CommonConnection.SendGridAuthToken = KeyVaultService.GetSecret(clientId, clientSecret, config["AuthToken"]);
            CommonConnection.SendGridTemplateId = config.GetSection("SendGrid:TemplateId").Value;
            CommonConnection.SendGridFromEmail = config.GetSection("SendGrid:FromEmail").Value;
            CommonConnection.SendGridFromUserName = config.GetSection("SendGrid:FromUserName").Value;
            CommonConnection.TwillioServiceId = KeyVaultService.GetSecret(clientId, clientSecret, config["ServiceId"]);
            CommonConnection.IsOnlyWhitelistAddresses = config["IsOnlyWhitelistAddresses"];
            CommonConnection.OperatingSystem = config["OperatingSystem"];
            CommonConnection.ExchangaAPIURL = config["ExchangaAPIURL"];
            CommonConnection.Auth02FAclient_id = config["Auth02FAclient_id"];
            CommonConnection.Auth02FAclient_secret = config["Auth02FAclient_secret"];

            CommonConnection.CompanyLogo = config["CompanyLogo"];
            CommonConnection.CompanyName = config["CompanyName"];
            CommonConnection.IsCommonFiatWallets = config["IsCommonFiatWallets"];
            CommonConnection.IsKycKybDefaultAddress = config["IsKycKybDefaultAddress"];
            CommonConnection.TransactionKpis = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "TransactionKpis").Select(c => c.ValueorJson).FirstOrDefault();


            CommonConnection.PaymentLink = GetConfig("PaymentUrl");
            //CommonConnection.MainAccountId = GetConfig("MainAccountId");
            CommonConnection.IsCoinwiseExchangeComissions = Convert.ToBoolean(config["IsCoinwiseExchangeComissions"]);
            CommonConnection.IsDepositTravelRuleEnabled = Convert.ToBoolean(config["IsDepositTravelRuleEnabled"]);
            CommonConnection.PooledAccount = config["PooledAccount"];
            CommonConnection.AppTheme = config["AppTheme"];
            CommonConnection.IsAddressBook = Convert.ToBoolean(config["IsAddressBook"]);
            CommonConnection.IsDynamicBank = Convert.ToBoolean(config["IsDynamicBank"]?.ToString() ?? "false");


            CommonConnection.ProvidersAndServices = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "ProvidersAndServices").Select(c => c.ValueorJson).FirstOrDefault();

            CommonConnection.ZendeskUrl = config["Zendesk:BaseUrl"];
            CommonConnection.ZendeskUserEmail = config["Zendesk:UserEmail"];
            CommonConnection.ZendeskApiToken = config["Zendesk:ApiToken"];


            CommonConnection.StripeSecreatKey = config["stripe:Secretkey"];
            CommonConnection.RefferalToken = KeyVaultService.GetSecret(clientId, clientSecret, config["RefferalToken"]);
            CommonConnection.TinyURL = KeyVaultService.GetSecret(clientId, clientSecret, config["TinyURL"]);
            CommonConnection.TinyDomain = KeyVaultService.GetSecret(clientId, clientSecret, config["TinyDomain"]);
            CommonConnection.ShortLinkBaseURL = config["ShortLinkBaseURL"];
        }
    }

    public class ResponseMessageMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseMessageMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            await _next(httpContext);

            if (!httpContext.Response.HasStarted)
            {
                switch (httpContext.Response.StatusCode)
                {
                    case 404:
                        await httpContext.Response.WriteAsJsonAsync(new { Message = "Method Not Found", Code = 404 });
                        return;
                }
            }
        }
    }
}
