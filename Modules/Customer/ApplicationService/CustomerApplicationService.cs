using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Customer.Entities;
using Core.API.Modules.Customer.ViewModels;
using Core.API.Modules.Kyc.ViewModel;
using Core.API.Modules.Team.ViewModels;
using Kendo.Mvc;
using Kendo.Mvc.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using NeoBankContainers.Services.Core.API.CardsModule.Security.Infra;
using NeoBankContainers.Services.Core.API.CardsModule.Security.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Context;
using NeoBankContainers.Services.Core.API.Modules.Customer.Entities;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.Infra;
using NeoBankContainers.Services.Core.API.Modules.DashBoard.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Team.Context;
using NeoBankContainers.Services.Core.API.Modules.Team.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using Nethereum.Web3;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Yellowblock.OtherParties.Services;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Yellowblock.Utils.ViewModel;
using static Yellowblock.Utils.CoinApiGeckoCache;
using static Yellowblock.Utils.EmailClient;
using Address = Core.API.Modules.Common.ViewModel.Address;
using AddressEntity = NeoBankContainers.Services.Core.API.Modules.Customer.Entities.AddressEntity;
using CommonConnection = Yellowblock.Utils.CommonConnection;
using CustomerEntity = NeoBankContainers.Services.Core.API.Modules.Customer.Entities.CustomerEntity;
using CustomerNotes = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.CustomerNotes;
using CustomerSecurityEntity = NeoBankContainers.Services.Core.API.Modules.Customer.Entities.CustomerSecurityEntity;
using EnvConfiguration = Yellowblock.Utils.EnvConfiguration;
using ILogger = Serilog.ILogger;
using Referral = NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels.Referral;
using RoleStatus = Core.API.Modules.Customer.ViewModels.RoleStatus;
using UserRoles = Core.API.Modules.Customer.ViewModels.UserRoles;
using VerificationS = NeoBankContainers.Services.Core.API.Modules.Common.ViewModel.VerificationS;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ApplicationService
{
    public class CustomerApplicationService : ICustomerApplicationService
    {
        private readonly ILogger _logger;
        private readonly CustomerContext _customerContext;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private static string CoinGeckokey = DashBoardLoggerConstants.coins;
        private readonly EmailClient emailClient = new();
        private readonly HttpContextAccessor _httpContextAccessor = new();

        public CustomerApplicationService(CustomerContext customerContext, ILogger logger, IConfiguration configuration, IMemoryCache cache)
        {
            _customerContext = customerContext;
            _logger = logger;
            _configuration = configuration;
            _cache = cache;
        }

        private readonly CurrencyConversion _currencyConversion = new();
        private readonly CoinApiGeckoCache _getCoinGeckoCache = new();
        private readonly Yellowblock.Utils.AuditLogInsertion _auditLogInsertion = new();
        private readonly AuditlogInfo _auditlogInfo = new();
        private readonly ActivityLogs _activityLogs = new();
        private readonly ExchangeRates _exchangeRates = new();

        #region Used

        #region Security Users

        public async Task<IQueryable<UsersSummary>> Users()
        {
            _logger.Verbose(SecurityLoggers.ServiceUsersStarted);
            _logger.Debug(SecurityLoggers.RetriveUsers);
            var user = (from member in _customerContext.CustomerEntities
                        join role in _customerContext.RolesEntities
                        on member.RoleId equals role.Id
                        where member.Role != null && member.Role.ToLower() == "Admin".ToLower()
                        orderby member.CreatedDate descending
                        select new UsersSummary()
                        {
                            Id = member.Id,
                            FirstName = member.FirstName,
                            LastName = member.LastName,
                            UserName = member.UserName,
                            Email = member.Email != null ? AesEncryptDecrypt.EncryptString(member.Email) : null,
                            RoleName = role.Role,
                            Status = member.Status,
                        }).AsQueryable();

            return await Task.FromResult(user);
        }

        public async Task<Users> UserDetails(Guid id)
        {
            _logger.Information(SecurityLoggers.FitchingUsersDataByIdTracePointStarted);
            var user = await (from member in _customerContext.CustomerEntities
                              join aspuser in _customerContext.AspNetUsersEntities
                                  on member.UserId.ToString() equals aspuser.Id
                              join role in _customerContext.RolesEntities
                                  on member.RoleId equals role.Id
                              where member.Id == id
                              select new Users
                              {
                                  Id = member.Id,
                                  UserName = member.UserName,
                                  FirstName = member.FirstName,
                                  LastName = member.LastName,
                                  Email = member.Email != null ? AesEncryptDecrypt.EncryptString(member.Email) : null,
                                  PhoneCode = member.PhoneCode != null ? AesEncryptDecrypt.EncryptString(member.PhoneCode) : null,
                                  PhoneNumber = member.PhoneNo != null ? AesEncryptDecrypt.EncryptString(member.PhoneNo) : null,
                                  RoleName = role.Role
                              }
                        ).FirstOrDefaultAsync();
            return user ?? new Users();

        }

        public async Task<bool> UserRole(UserRoles model, Guid userroleId)
        {
            SaveUserDecryptMethod(model);
            await ValidatePhoneNumberAsync(model.PhoneCode, model.PhoneNumber);
            bool Isnew = false;
            var userrole = await _customerContext.CustomerEntities.Where(x => x.Id == userroleId).FirstOrDefaultAsync();

            if (userrole != null)
            {
                userrole.RoleId = model.RoleId;
                userrole.ModifiedBy = model.ModifiedBy;
                userrole.ModifiedDate = DateTime.UtcNow;
                _customerContext.CustomerEntities.Update(userrole);
            }
            else
            {
                Isnew = true;
                var customerEntity = await _customerContext.CustomerEntities.Where(x => x.Email.ToLower() == model.Email.ToLower() || x.UserName.ToLower() == model.UserName.ToLower()).FirstOrDefaultAsync();
                var aspnetusers = await _customerContext.AspNetUsersEntities.Where(x => x.Email.ToLower() == model.Email.ToLower() || x.UserName.ToLower() == model.UserName.ToLower()).FirstOrDefaultAsync();
                if (customerEntity != null || aspnetusers != null)
                {
                    throw new DomainException(SecurityConstants.UserNameorEmailalreadyexists);
                }
                else
                {
                    customerEntity = new CustomerEntity();
                    customerEntity.Id = Guid.NewGuid();
                    model.Id = customerEntity.Id;
                    customerEntity.RoleId = model.RoleId;
                    customerEntity.UserId = Guid.NewGuid();
                    model.UserId = customerEntity.UserId.ToString();
                    customerEntity.FirstName = model.FirstName != null ? model.FirstName : null;
                    customerEntity.LastName = model.LastName != null ? model.LastName : null;
                    customerEntity.FullName = (model.FirstName != null ? model.FirstName : null) + " " + (model.LastName != null ? model.LastName : null);
                    customerEntity.UserName = model.UserName;
                    customerEntity.Reference = GenerateRandomString();
                    customerEntity.Role = "Admin";
                    customerEntity.Status = RecordStatus.Active;
                    customerEntity.CreatedDate = DateTime.Now;
                    customerEntity.PhoneCode = model.PhoneCode;
                    customerEntity.PhoneNo = model.PhoneNumber;
                    customerEntity.UserCreated = model.CreatedBy;
                    customerEntity.Email = model.Email;
                    customerEntity.IsEmailVerified = false;
                    _customerContext.CustomerEntities.Add(customerEntity);

                    AspNetUsersEntity aspNetUsers = new AspNetUsersEntity();
                    aspNetUsers.Id = customerEntity.UserId.ToString();
                    aspNetUsers.UserName = model.UserName;
                    aspNetUsers.NormalizedUserName = model.UserName?.ToUpper() ?? string.Empty;
                    aspNetUsers.Email = model.Email;
                    aspNetUsers.EmailConfirmed = false;
                    aspNetUsers.NormalizedEmail = model.Email?.ToUpper() ?? string.Empty;
                    aspNetUsers.PhoneNumber = model.PhoneNumber;
                    aspNetUsers.PasswordHash = "$2b$10$zDRx/3k1bHrKbxwM.9nBMeBTpzfFng8OW1a.L2MBXrqVtCNnG8lc2";
                    aspNetUsers.TwoFactorEnabled = true;
                    _customerContext.AspNetUsersEntities.Add(aspNetUsers);
                }
            }

            await _customerContext.SaveChangesAsync();

            if (Isnew)
            {
                InsertASPnetUserClaims(model);

                ResetPassWord(model.Email ?? string.Empty);

            }
            //_auditLogInsertion.InsertAuditLog(userrole.Id, CustomerConstants.Settings, CustomerConstants.Users, "", "", model.Metadata, JsonConvert.SerializeObject(model), "User Creation", userrole.Id, _logger, _configuration);
            return true;
        }

        private async Task ValidatePhoneNumberAsync(string phoneCode, string phoneNumber)
        {
            //var decryptedPhoneCode = string.IsNullOrEmpty(model.PhoneCode) ? model.PhoneCode : AesEncryptDecrypt.DecryptString(model.PhoneCode);

            var countryIsoTwo = await _customerContext.countryEntities.Where(x => x.MobileCode == phoneCode).Select(x => x.IsoTwo).FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(countryIsoTwo))
            {
                if (!PhoneNumberUtils.IsValid(countryIsoTwo, phoneNumber ?? string.Empty))
                {
                    throw new DomainException(CommonConstants.Invalidphonenumber);
                }
            }
        }
        public async Task<string> RoleStatusUpdate(RoleStatus model, Guid id, string type)
        {
            _logger.Information(SecurityLoggers.UserActiveInactiveObject, model);

            RoleStatusMethod(model, id);
            model.TableName = (model.TableName == "Security.UserRole") ? "Member.Customer" : model.TableName;

            int statusNew = type.ToLower() == "enable" ? 1 : 2;

            var sql = $@"UPDATE {model.TableName} SET Status = @status, ModifiedBy = @modifiedBy, ModifiedDate = GETUTCDATE() WHERE Id = @id";

            await _customerContext.Database.ExecuteSqlRawAsync(
                sql,
                new SqlParameter("@status", statusNew),
                new SqlParameter("@modifiedBy", model.ModifiedBy),
                new SqlParameter("@id", id)
            );

            UpdateRoleInCustomer(model, id, statusNew);

            return $"Successfully {(type.ToLower() == "enable" ? "enabled" : "disabled")}";
        }

        #endregion Security Users

        public async Task<string> CustomerReferralUpdate(CustomerReferralUpdate customerReferral, Guid customerId)
        {
            var customerData = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                if (customerData.Reference == customerReferral.ReferralCode)
                {
                    throw new DomainException("Cannot use your own referral code.");
                }
                if (customerReferral.ReferralCode != "null" && !string.IsNullOrEmpty(customerReferral.ReferralCode))
                {
                    var customerReferralData = await _customerContext.CustomerEntities.Where(x => x.Reference == customerReferral.ReferralCode && x.State.ToLower() == "approved").FirstOrDefaultAsync();

                    if (customerReferralData != null)
                    {
                        customerData.ReferralCode = customerReferral.ReferralCode;
                        customerData.ModifiedBy = customerReferral.ModifiedBy;
                        customerData.ModifiedDate = customerReferral.ModifiedDate;
                    }
                    else
                    {
                        throw new DomainException(CommonConstants.PleaseProvideValidReferralCode);
                    }
                }
                else if (string.IsNullOrEmpty(customerReferral.ReferralCode))
                {
                    customerData.ReferralCode = string.Empty;
                    customerData.ModifiedBy = customerReferral.ModifiedBy;
                    customerData.ModifiedDate = customerReferral.ModifiedDate;
                }
                _customerContext.CustomerEntities.Update(customerData);
                await _customerContext.SaveChangesAsync();
            }
            return "Ok";
        }

        public async Task<string> CustomersPending(string CustomerIds)
        {
            var customersPendingState = await _customerContext.CustomerEntities.Where(a => a.State.ToLower() == "registered" && a.FirstName != null && a.Reference == CustomerIds).ToListAsync();
            if (customersPendingState.Count > 0)
            {
                foreach (var customerData in customersPendingState)
                {
                    Verification verification = new Verification();
                    verification.CustomerId = customerData.Id;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);

                    await sender.SendMessage(verification);
                }
                return "Ok";
            }
            return "There is No Record Data";
        }

        public async Task<IQueryable<AffiliateUsers>> GetAffiliateCustomers(Guid customerId)
        {
            var affiliateCustomers = await _customerContext.CustomerEntities.Where(c => c.ReferralCode == customerId.ToString()).Select(c => new AffiliateUsers()
            {
                CustomerId = c.Id,
                FullName = c.FullName,
                UserName = c.UserName,
                Country = c.Country,
                Email = c.Email,
                ReferenceId = c.Reference,
                CreatedDate = c.CreatedDate,
                Status = c.State,
            }).OrderByDescending(c => c.CreatedDate).ToListAsync();
            return affiliateCustomers.AsQueryable();
        }

        public async Task<string> UpdateTheme(UpdateTheme updateCustomerTheme)
        {
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == updateCustomerTheme.CustomerId).FirstOrDefaultAsync();
            if (customer == null)
            {
                _logger.Error("Customer with ID {CustomerIds} not found.", updateCustomerTheme.CustomerId);
                return "Customer not found.";
            }
            customer.Theme = updateCustomerTheme.Theme;
            _customerContext.CustomerEntities.Update(customer);
            await _customerContext.SaveChangesAsync();
            return "Ok";
        }

        public async Task<string> UpdateLogo(UpdateLogoVM updateLogo, Guid customerId)
        {
            _logger.Information(LoggerMessages.UpdateLogoExecutionCompletedInService);
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null)
            {
                customer.ReferralLogo = updateLogo.Logo;
                _customerContext.CustomerEntities.Update(customer);
                await _customerContext.SaveChangesAsync();
            }
            _logger.Information(LoggerMessages.UpdateLogoExecutionCompletedInService);
            return CommonConstants.UpdateBusinessLogoUpdatedSuccessfully;
        }

        public async Task<string> UpdateAccountState(Guid customerId)
        {
            _logger.Information(LoggerMessages.UpdateAccountStateExecutionStartedInService);
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null)
            {
                customer.State = "Closed";
                customer.ModifiedDate = DateTime.UtcNow;
                _customerContext.CustomerEntities.Update(customer);
                await _customerContext.SaveChangesAsync();
            }
            _logger.Information(LoggerMessages.UpdateAccountStateExecutionCompletedInService);
            return CommonConstants.UpdateAccountStateUpdatedSuccessfully;
        }

        public async Task<string> UpdateKYCState(KycStateVM kYCState, Guid customerId)
        {
            _logger.Information(LoggerMessages.UpdateKYCStateExecutionStartedInService);
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null)
            {
                customer.KYCState = kYCState.KycState;
                _customerContext.CustomerEntities.Update(customer);
                await _customerContext.SaveChangesAsync();

                string type = (customer.AccountType?.ToLower() ?? string.Empty) == CommonConstants.Business.ToLower() ? CommonConstants.KYB : CommonConstants.KYC;
                Nofitications.SendNofitications(customer.Id, type, $"Your {type} verification has been {kYCState.KycState}.", CommonConstants.Customer, "Customer");
            }
            _logger.Information(LoggerMessages.UpdateKYCStateExecutionCompletedInService);
            return CommonConstants.KycStateUpdatedSuccessfully;
        }




        private static void DycryptpersonalDetails(Signup model)
        {
            model.PhoneCode = string.IsNullOrEmpty(model.PhoneCode) ? model.PhoneCode : AesEncryptDecrypt.DecryptString(model.PhoneCode);
            model.PhoneNo = string.IsNullOrEmpty(model.PhoneNo) ? model.PhoneNo : AesEncryptDecrypt.DecryptString(model.PhoneNo);
        }

        private static void DycryptbusinessDetails(Business model)
        {
            model.PhoneCode = string.IsNullOrEmpty(model.PhoneCode) ? model.PhoneCode : AesEncryptDecrypt.DecryptString(model.PhoneCode);
            model.PhoneNo = string.IsNullOrEmpty(model.PhoneNo) ? model.PhoneNo : AesEncryptDecrypt.DecryptString(model.PhoneNo);
        }




        private async Task<string> SaveCustomer(Signup signupVM, Guid customerId, bool isAdmin, string? accountType, string? firstName, string? lastName, string? gender, DateTime? DOB, DateTime? incorporationDate, string? businessName, string? accountName)
        {
            if (CommonConnection.ApplicationName.ToLower() == CommonConstants.Mlm.ToLower() || CommonConnection.ApplicationName.ToLower() == CommonConstants.Blaze.ToLower())
            {
                await ValidationsForCustomerRegistration(signupVM, firstName, lastName, businessName, accountName);
            }

            if (signupVM.IsAccepted != true)
            {
                throw new DomainException("You must accept the Terms and Conditions to proceed.");
            }

            if (CommonConnection.IsPhoneNumberUnique)
            {
                bool isPhoneDuplicate = await _customerContext.CustomerEntities
                    .AnyAsync(c => c.PhoneCode == signupVM.PhoneCode
                                && c.PhoneNo == signupVM.PhoneNo
                                && c.Id != customerId);

                if (isPhoneDuplicate)
                {
                    throw new DomainException("Phone number already exists. Please try another number.");
                }
            }

            Customers customer = new Customers();
            var configQuery = CommonConnection.RegistrationProcess;

            var res = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
            var isKycRequired = res?.IsKycRequired ?? false;
            var isEmailApprovalRequired = res?.IsEmailApprovalRequired ?? false;
            var isPhNoApprovalRequired = res?.IsPhNoApprovalRequired ?? false;
            var isReferralRequired = res?.IsReferralRequiredOrNot ?? false;
            var isReferralMandatory = res?.IsReferralMandatory ?? false;
            var isAddressMandatory = res?.IsAddressRequiredWhileSignup ?? false;
            var isApprovalRequireWhileSignup = res?.IsApprovalRequireWhileSignup ?? false;
            var isInitialVaultRequired = res?.IsInitialVaultRequired ?? false;
            var customerReferralValueType = res?.ReferralValueType ?? string.Empty;
            var IsInitialKycRequired = res?.IsInitialKycRequired ?? false;
            CustomerEntity? customerEntity = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            customerEntity = MemberModel2Entity(customerEntity, signupVM, isReferralRequired, accountType, firstName, lastName, gender, DOB, incorporationDate, businessName);
            EmailandKycVerify(signupVM, isKycRequired, isEmailApprovalRequired, customerEntity, isReferralRequired);
            customerEntity.State = IsInitialKycRequired ? "Approval In Progress" : CommonConstants.Approved;
            customerEntity.ReferralValue = customerReferralValueType;
            FillModel2Entity(customer, isReferralRequired, isReferralMandatory, customerEntity);

            await UniversityAddAndUpdate(signupVM, customerId, customerEntity);

            var userData = await _customerContext.AspNetUsersEntities.FirstOrDefaultAsync(c => c.Id == customerEntity.UserId.ToString());
            if (userData != null)
            {
                userData.PhoneNumber = signupVM.PhoneNo;
                PhonenoandEmailApproval(signupVM, isEmailApprovalRequired, isPhNoApprovalRequired, userData, customerEntity);
                _customerContext.AspNetUsersEntities.Update(userData);
            }
            if (isAddressMandatory)
            {
                var addressEntity = new AddressEntity
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customer.Id,
                    FavoriteName = customer.FullName,
                    Email = customer.Email,
                    PhoneCode = customer.Phonecode,
                    PhoneNumber = customer.PhoneNo,
                    Country = customer.Country,
                    IsDummyAddress = false,
                    IsDefault = true,
                    CreatedBy = customer.UserName,
                    CreatedDate = DateTime.UtcNow,
                    PostalCode = signupVM.PostalCode,
                    //Town = signupVM.Town
                };

                _customerContext.AddressEntities.Add(addressEntity);
            }


            if (!isAdmin)
            {
                customerId = customerEntity.Id;

                var securityTypes = new[]
                {
        CommonConstants.EmailVerification,
        CommonConstants.PhoneVerification,
        CommonConstants.TwoFactorVerification
    };

                foreach (var securityType in securityTypes)
                {
                    var securityEntry = new CustomerSecurityEntity
                    {
                        Id = Guid.NewGuid(),
                        CustomerId = customerEntity.Id,
                        SecurityType = securityType
                    };

                    _customerContext.customerSecurityEntities.Add(securityEntry);
                }
            }


            var customers = await _customerContext.CustomerEntities.Where(x => x.Id == signupVM.ReferralId).FirstOrDefaultAsync();
            if (customers != null && customers.Reference != null)
            {
                customerEntity.ReferralCustomerId = customers.Id;
                customerEntity.ReferralCode = customers.Reference;
                if (customers.AccountType?.ToLower() == CommonConstants.Affiliate.ToLower())
                {
                    customerEntity.AffiliateReferralCode = customers.Reference;
                }
                else
                    customerEntity.AffiliateReferralCode = customers.AffiliateReferralCode;
                if ((customers.AccountType?.ToLower() == CommonConstants.Business.ToLower() && customers.ReferralCustomerId != Guid.Empty && customers.ReferralCustomerId != null) || customers.AccountType?.ToLower() == CommonConstants.Affiliate.ToLower())
                {
                    customerEntity.ReferralLogo = customers.ReferralLogo;
                }

            }

            var role = _customerContext.RolesEntities.Where(a => (a.AppName ?? string.Empty).ToLower() == CommonConstants.Customer.ToLower() && a.Status == 1).AsQueryable();
            if (customerEntity.Role == "Employee")
            {
                customerEntity.RoleId = role.Where(a => a.Role == "Employee").Select(a => a.Id).FirstOrDefault();
            }
            else
            {
                customerEntity.RoleId = role.Where(a => a.Role == accountType).Select(a => a.Id).FirstOrDefault();
            }

            if (isInitialVaultRequired == true)
            {
                customerEntity.PooledAccount = CommonConnection.PooledAccount;
            }

            _customerContext.CustomerEntities.Update(customerEntity);


            if (isKycRequired == true)
            {
                var activity = new ActivityModel
                {
                    CustomerId = customerId,
                    TypeId = customerId,
                    Feature = "Onboarding",
                    Action = "Sumsub",
                    RouteMethod = "api/activity/sumsub",
                    Payload = "",
                    RetryCount = 0,
                    Status = "Pending",
                    Recorder = 1,
                    Url = CommonConnection.ActivityURL
                };

                _activityLogs.InsertActivityLog(activity);
            }

            var oldstate = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).Select(x => x.State).FirstOrDefaultAsync();
            if (oldstate != null)
            {
                Customer.Entities.StatusHistory saveStatusHistory = SaveCustomersStatusHistory(customerEntity, customer, oldstate);
            }
            //  await _customerContext.SaveChangesAsync();



            _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customerEntity.Id, CommonConstants.RegistrationProcess, signupVM.Metadata ?? string.Empty, _logger, _configuration));


            await UpdateCustomerMembershipType(customerEntity.Id);
            await UpdateAspnetuserClaims(customerEntity);
            await _customerContext.SaveChangesAsync();
            #region Servicebus code
            if (CommonConnection.Env.ToLower() != "Web3".ToLower())
            {
                await FillVaultCreation(signupVM, customer, isApprovalRequireWhileSignup, isInitialVaultRequired, customerEntity, isPhNoApprovalRequired);
            }
            #endregion Servicebus code

            if (CommonConnection.ApplicationName.ToLower() == CommonConstants.Mlm.ToLower() || CommonConnection.ApplicationName.ToLower() == CommonConstants.Blaze.ToLower())
            {
                var isAffiliateNetworkEnable = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.IsAffiliateNetworkEnable).Select(c => c.ValueorJson).FirstOrDefault();
                if (Convert.ToBoolean(isAffiliateNetworkEnable) == true)
                {
                    SBPublisher networkSender = new SBPublisher(_configuration, _logger, _configuration.GetSection("MemberNetworks:ServiceBusPublisher").Value, _configuration.GetSection("MemberNetworks:ServiceBusTopic").Value);
                    await networkSender.SendMessage(customerEntity.Id);
                }
            }
            if (customerEntity != null)
            {
                if (IsInitialKycRequired == true)
                {
                    EmailNotifications.NotificationServiceBus(customerEntity.Id, customerEntity.UserId, CustomerConstants.Onboard, "Registration", customerEntity.State, _configuration, _logger);
                }
                else
                {
                    // await Nofitications.SendNofitications(customerEntity.Id, "Customer", $"Your Account verification has been successfully approved.", "Account", "Customer");
                    EmailNotifications.NotificationServiceBus(customerEntity.Id, customerEntity.UserId, CustomerConstants.Onboard, "Registration", CommonConstants.Approved, _configuration, _logger);
                }
            }
            return "Customer Registered Successfully.";
        }

        private async Task UniversityAddAndUpdate(Signup signupVM, Guid customerId, CustomerEntity customerEntity)
        {
            var university = signupVM?.UniversityDetails;
            if (university != null)
            {


                bool hasUniversityData =
                    signupVM != null &&
                    (!string.IsNullOrWhiteSpace(university.ApplicantType) ||
                     !string.IsNullOrWhiteSpace(university.ProgramType) ||
                     university.IntendedStartDate.HasValue ||
                     !string.IsNullOrWhiteSpace(university.CurrentUniversity) ||
                     !string.IsNullOrWhiteSpace(university.UniversityOrInstitution) ||
                     !string.IsNullOrWhiteSpace(university.AdditionalMessage) ||
                     !string.IsNullOrWhiteSpace(university.DestinationCountry));
                if (!hasUniversityData)
                    return;
                var existingUniversity = await _customerContext.universityDetails.FirstOrDefaultAsync(x => x.CustomerId == customerId);
                if (existingUniversity == null)
                {
                    _logger.Information(CommonConstants.UniversityDetailsSavingStarted);
                    await SaveUniversityDetails(signupVM, customerEntity);
                    _logger.Information(CommonConstants.UniversityDetailsSavingCompleted);
                }
                else
                {
                    _logger.Information(CommonConstants.UpdateUniversityDeatilsStarted);
                    await UpdateUniversityDeatils(signupVM, existingUniversity);
                    _logger.Information(CommonConstants.UpdateUniversityDeatilsCompleted);
                }
            }
        }

        private async Task UpdateUniversityDeatils(Signup signupVM, UniversityDetails university)
        {
            if (university != null)
            {
                university.ApplicantType = signupVM.UniversityDetails.ApplicantType;
                university.ProgramType = signupVM.UniversityDetails.ProgramType;
                university.IntendedStartDate = signupVM.UniversityDetails.IntendedStartDate;
                university.CurrentUniversity = signupVM.UniversityDetails.CurrentUniversity;
                university.UniversityOrInstitution = signupVM.UniversityDetails.UniversityOrInstitution;
                university.AdditionalMessage = signupVM.UniversityDetails.AdditionalMessage;
                university.CreatedDate = DateTime.UtcNow;
                university.DestinationCountry = signupVM.UniversityDetails.DestinationCountry;

                _customerContext.universityDetails.Update(university);
            }
        }

        private async Task SaveUniversityDetails(Signup signupVM, CustomerEntity customerEntity)
        {
            UniversityDetails universityDetails = new UniversityDetails();
            universityDetails.Id = Guid.NewGuid();
            universityDetails.CustomerId = customerEntity.Id;
            universityDetails.ApplicantType = signupVM.UniversityDetails.ApplicantType;
            universityDetails.ProgramType = signupVM.UniversityDetails.ProgramType;
            universityDetails.IntendedStartDate = signupVM.UniversityDetails.IntendedStartDate;
            universityDetails.CurrentUniversity = signupVM.UniversityDetails.CurrentUniversity;
            universityDetails.UniversityOrInstitution = signupVM.UniversityDetails.UniversityOrInstitution;
            universityDetails.AdditionalMessage = signupVM.UniversityDetails.AdditionalMessage;
            universityDetails.CreatedDate = DateTime.UtcNow;
            universityDetails.DestinationCountry = signupVM.UniversityDetails.DestinationCountry;

            await _customerContext.universityDetails.AddAsync(universityDetails);
        }

        private async Task ValidationsForCustomerRegistration(Signup signupVM, string? FirstName, string? LastName, string? BusinessName, string? AccountName)
        {
            var firstName = FirstName?.Trim().ToLower();
            var lastName = LastName?.Trim().ToLower();
            var businessName = BusinessName?.Trim().ToLower();
            var fullName = $"{firstName ?? string.Empty} {lastName ?? string.Empty}".Trim();
            var accountName = AccountName?.Trim().ToLower();
            var name = !string.IsNullOrEmpty(businessName) ? businessName : !string.IsNullOrEmpty(accountName) ? accountName : ((firstName != null ? firstName + " " : string.Empty) + (lastName != null ? lastName : string.Empty));

            var isEdit = signupVM.Id != Guid.Empty;
            var potentialConflicts = await _customerContext.CustomerEntities
                .Where(x =>
                    (name != null && (x.FullName ?? string.Empty).ToLower() == name.ToLower() && x.AccountName == name))
                .Select(x => new { x.Id, x.FullName, x.Email, x.UserName, x.AccountName })
                .ToListAsync();

            foreach (var existCustomers in potentialConflicts)
            {
                if ((!isEdit || existCustomers.Id != signupVM.Id) && existCustomers.FullName?.ToLower() == name)
                {
                    if (existCustomers.FullName?.ToLower() == name)
                        throw new DomainException(LoggerMessages.UserExistWithThisName);
                    if (existCustomers.AccountName?.ToLower() == name)
                        throw new DomainException(LoggerMessages.AccountNameAlredyExists);
                }
            }
        }
        public string GenerateRandomString()
        {
            int length = 10;
            StringBuilder str_build = new();
            Random random = new();
            char letter;
            for (int i = 0; i < length; i++)
            {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }
            return str_build.ToString();
        }

        public void insertAudit(string message)
        {
            string cn = CommonConnection.DBConnection;
            SqlConnection sqlConnection = new SqlConnection(cn);
            string query = "insert into Common.exception(id,ExceptionMessage) values('" + Guid.NewGuid() + "', '" + message + "')";
            SqlCommand cmd = new SqlCommand(query, sqlConnection);
            sqlConnection.Open();
            cmd.ExecuteNonQuery();
            sqlConnection.Close();
        }

        public async Task<CustomerProfile> GetCustomerDetails(Guid customerId)
        {
            try
            {

                _logger.Information(CommonConstants.MemberDetailsByUserId_Execution_Started_InService, customerId);

                var customer = await (from member in _customerContext.CustomerEntities.AsNoTracking()
                                      join aspnetusers in _customerContext.AspNetUsersEntities.AsNoTracking()
                                      on member.UserId.ToString() equals aspnetusers.Id
                                      where member.Id == customerId
                                      select new
                                      {
                                          member,
                                          aspnetusers.PhoneNumberConfirmed,
                                          aspnetusers.EmailConfirmed
                                      }).FirstOrDefaultAsync();

                if (customer == null)
                {
                    _logger.Warning("Customer not found for ID: {CustomerId}", customerId);
                    return new CustomerProfile();
                }
                var universityDetails = await _customerContext.universityDetails.Where(x => x.CustomerId == customerId).FirstOrDefaultAsync();
                var customerData = new CustomerProfile
                {
                    Id = customer.member.Id,
                    Name = customer.member.FullName,
                    Email = !string.IsNullOrEmpty(customer.member.Email) ? AesEncryptDecrypt.EncryptString(customer.member.Email) : null,
                    AccountType = customer.member.AccountType,
                    Role = !string.IsNullOrEmpty(customer.member.Role) ? AesEncryptDecrypt.EncryptString(customer.member.Role) : null,
                    KYCStatus = customer.member.KYCState,
                    Remarks = customer.member.Remarks,
                    ClientSecretKey = CommonConnection.SecretKey,
                    Currency = customer.member.Currency,
                    CustomerState = customer.member.State,
                    DarkThemeLogo = customer.member.ReferralLogo,
                    BrandLogo = customer.member.ReferralLogo,
                    CurrentKycState = customer.member.CustomerSteps,
                    KycLevel = customer.member.KycLevel,
                    Image = customer.member.ProfilePic,
                    PhoneNumber = !string.IsNullOrEmpty(customer.member.PhoneNo) ? AesEncryptDecrypt.EncryptString(customer.member.PhoneNo) : null,
                    AffrontKyc = customer.member.KYCState != null && customer.member.KYCState.ToLower() == CommonConstants.Approved.ToLower() ? false : true,
                    PhoneCode = !string.IsNullOrEmpty(customer.member.PhoneCode) ? AesEncryptDecrypt.EncryptString(customer.member.PhoneCode) : null,
                    ReferralCustomerId = customer.member.ReferralCustomerId,
                    Theme = customer.member.Theme,
                    PooledAccount = customer.member.PooledAccount,
                    DocumentState = customer.member.DocumentState,
                    PaymentStatus = customer.member.PaymentStatus,
                    ApplicantType = universityDetails?.ApplicantType,
                    CurrentUniversity = universityDetails?.CurrentUniversity,
                    IntendedStartDate = universityDetails?.IntendedStartDate,
                    UniversityOrInstitution = universityDetails?.UniversityOrInstitution,
                    ProgramType = universityDetails?.ProgramType,
                    AdditionalMessage = universityDetails?.AdditionalMessage,
                    Documents = universityDetails?.Documents,
                    CreatedDate = universityDetails?.CreatedDate,
                    DestinationCountry = universityDetails?.DestinationCountry,
                    FirstName = customer.member.FirstName,
                    LastName = customer.member.LastName,
                    Gender = customer.member.Gender,
                    CountryOfResidence = customer.member.Country,

                };

                await AddingClientLogo(customerData, customer.member);
                await CheckandFillEmployee(customerData);
                await SetupApprovals(customerData, customer.PhoneNumberConfirmed, customer.EmailConfirmed ?? false, customer.member.IsSubscribed ?? false, customerId);
                await FillSecurityCasesAndNotifications(customerId, customerData);


                var envConfig = EnvConfiguration.GetENVConfiguration.config
                    .Where(c => c.Name == "IsPackageMode" || c.Name == "IsInitialSubscriptionRequired")
                    .ToDictionary(c => c.Name, c => c.ValueorJson);

                bool isPackageMode = Convert.ToBoolean(envConfig.GetValueOrDefault("IsPackageMode"));
                bool isInitialSubscriptionRequired = Convert.ToBoolean(envConfig.GetValueOrDefault("IsInitialSubscriptionRequired"));

                customerData.Metadata ??= new Dictionary<string, object>();
                customerData.Metadata[CustomerConstants.IsPackageMode] = isPackageMode;
                customerData.Metadata[CustomerConstants.IsInitialSubscriptionRequired] = isInitialSubscriptionRequired;


                var envConfigs = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "PayeeCompliance" || c.Name == "Sum Sub").ToDictionary(c => c.Name, c => c.ValueorJson);



                var sumSubValue = envConfigs.GetValueOrDefault("Sum Sub");

                if (!string.IsNullOrEmpty(sumSubValue))
                {

                    var kycAndKybJson = JsonConvert.DeserializeObject<Dictionary<string, string>>(sumSubValue);

                    if (kycAndKybJson != null)
                    {

                        customerData.Metadata[CustomerConstants.KycLevel] = kycAndKybJson.GetValueOrDefault("kyc");
                        customerData.Metadata[CustomerConstants.KybLevel] = kycAndKybJson.GetValueOrDefault("kyb");
                    }
                }
                PayeeComplaince(customerData, envConfigs);
                if (customer.member.State == "Rejected" || customer.member.State == "Closed")
                {
                    customerData.Reason = customer.member.Remarks;
                }
                if (customer.member.ReferralCustomerId != null)
                {
                    var customerRef = await _customerContext.CustomerEntities.Where(x => x.Id == customer.member.ReferralCustomerId).Select(x => new{ x.FullName, x.Reference }).FirstOrDefaultAsync();
                    customerData.CustomerReferralFullName = customerRef.FullName;
                    customerData.CustomerReferralCode = customerRef.Reference;

                }
                customerData.KycRemarks = customer.member.KycRemarks;
                customerData.ReKYC = customer.member.ReKYC;
                var commissionFee = await _customerContext.CommissionsMasterEntities.Where(x => x.Id == customer.member.CommissionMasterId).FirstOrDefaultAsync();
                customerData.PaymentFee = SetFiat(commissionFee?.Amount ?? 0.00M);
                _logger.Information(CommonConstants.MemberDetailsByUserId_Execution_Completed);
                return customerData;

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        private void PayeeComplaince(CustomerProfile customerData, Dictionary<string, string> envConfigs)
        {
            var payeeComplianceJson = envConfigs.GetValueOrDefault("PayeeCompliance");
            if (!string.IsNullOrEmpty(payeeComplianceJson))
            {
                var payeeComplianceData = JsonConvert.DeserializeObject<Dictionary<string, string>>(payeeComplianceJson);

                if (payeeComplianceData != null && payeeComplianceData.TryGetValue("PayeeCompliance", out var payeeValue))
                {
                    customerData.PayeeCompliance = payeeValue;
                }
            }
        }

        public async Task<string> CloseAccount(Guid customerId)
        {
            var customer = await _customerContext.CustomerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            if (customer == null)
                throw new DomainException("Customer Not Found");

            customer.Status = RecordStatus.Inactive;
            customer.State = "Closed";
            _customerContext.CustomerEntities.Update(customer);
            await _customerContext.SaveChangesAsync();

            return "Customer status updated to disabled.";
        }

        public async Task<string> SavePersonalAccount(Personal personal, Guid customerId, bool isAdmin, string accountType)
        {
            if (personal == null)
                ArgumentNullException.ThrowIfNull(personal, nameof(personal));

            ValidateParameters(personal);

            DycryptpersonalDetails(personal);
            return await SaveCustomer(personal, customerId, isAdmin, accountType, personal.FirstName, personal.LastName, personal.Gender, personal.DOB, null, null, personal.AccountName);
        }

        Task<CustomerNotes> ICustomerApplicationService.CustomerStateChange(Guid CustomerId)
        {
            throw new NotImplementedException();
        }

        public async Task<string> SaveBusinessAccount(Business business, Guid customerId, bool isAdmin, string accountType)
        {
            if (business == null)
                ArgumentNullException.ThrowIfNull(business, nameof(business));

            ValidateBusinessParameters(business);

            DycryptbusinessDetails(business);
            return await SaveCustomer(business, customerId, isAdmin, accountType, null, null, null, null, business.IncorporationDate, business.BusinessName, null);
        }



        public async Task<PersonalProfile> GetPersonalProfile(Guid customerId)
        {
            _logger.Information("GetPersonalProfile Execution started");
            var result = await (from customer in _customerContext.CustomerEntities
                                join userProfile in _customerContext.userProfileEntities
                                    on customer.Id equals userProfile.ExternalUserId into userProfiles
                                from userProfile in userProfiles.DefaultIfEmpty()
                                join companyInfo in _customerContext.CompanyInformation
                                    on userProfile.Id equals companyInfo.UserProfileId into companyInfos
                                from companyInfo in companyInfos.DefaultIfEmpty()
                                where customer.Id == customerId
                                select new
                                {
                                    customer,
                                    userProfile,
                                    companyInfo
                                }
                           ).FirstOrDefaultAsync();
            //var customer = await _customerContext.CustomerEntities
            //    .FirstOrDefaultAsync(a => a.Id == customerId);

            if (result.customer == null)
                throw new DomainException("Customer not found.");

            var profile = new PersonalProfile
            {
                FirstName = result.customer.FirstName,
                LastName = result.customer.LastName,
                FullName = $"{result.customer.FirstName} {result.customer.LastName}",
                UserName = result.customer.UserName,
                DOB = result.customer.DOB,
                Email = EncryptIfNotNull(result.customer.Email),
                PhoneNumber = EncryptIfNotNull(result.customer.PhoneNo),
                PhoneCode = EncryptIfNotNull(result.customer.PhoneCode),
                Country = result.customer?.Country ?? result.userProfile?.Country,
                Reference = EncryptIfNotNull(result.customer.Reference),
                AccountType = result.customer.AccountType,
                Logo = result.customer.ProfilePic,
                Gender = result.customer.Gender,
                State = null,
                City = result.userProfile?.City,
                Line1 = result.companyInfo?.Street ?? result.userProfile?.Street,
                PostalCode = result.companyInfo?.PostCode ?? result.userProfile?.PostalCode,
            };
            _logger.Information("GetPersonalProfile Execution completed");

            return profile;
        }

        private string? EncryptIfNotNull(string? value)
        {
            return string.IsNullOrEmpty(value) ? null : AesEncryptDecrypt.EncryptString(value);
        }


        public async Task<BusinessProfile> GetBusinessProfile(Guid customerId)
        {
            _logger.Information("GetBusinessProfile Execution started");
            // var customer = await _customerContext.CustomerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            var result = await (from customer in _customerContext.CustomerEntities
                                join userProfile in _customerContext.userProfileEntities
                                    on customer.Id equals userProfile.ExternalUserId into userProfiles
                                from userProfile in userProfiles.DefaultIfEmpty()
                                join companyInfo in _customerContext.CompanyInformation
                                    on userProfile.Id equals companyInfo.UserProfileId into companyInfos
                                from companyInfo in companyInfos.DefaultIfEmpty()
                                where customer.Id == customerId
                                select new
                                {
                                    customer,
                                    userProfile,
                                    companyInfo
                                }
                            ).FirstOrDefaultAsync();

            if (result?.customer == null)
                throw new DomainException("customer not found.");

            var profile = new BusinessProfile
            {
                BusinessName = result.customer?.BusinessName ?? string.Empty,
                IncorporationDate = result.customer?.IncorporationDate,
                Logo = result.customer?.ProfilePic,
                Email = EncryptIfNotNull(result.customer?.Email),
                PhoneNumber = EncryptIfNotNull(result.customer?.PhoneNo),
                PhoneCode = EncryptIfNotNull(result.customer?.PhoneCode),

                Country = result.customer?.Country ?? result.userProfile?.Country ?? string.Empty,
                State = result.companyInfo?.State ?? string.Empty,
                City = result.userProfile?.City ?? string.Empty,
                Line1 = result.companyInfo?.Street ?? result.userProfile?.Street ?? string.Empty,
                PostalCode = result.companyInfo?.PostCode ?? string.Empty,

                Reference = EncryptIfNotNull(result.customer?.Reference),
                AccountType = result.customer?.AccountType ?? string.Empty,
                ReferralLogo = result.customer?.ReferralLogo,
                UserName = result.customer?.UserName ?? string.Empty
            };

            return profile;
        }



        public async Task<IQueryable<ViewModels.Customer>> GetCustomerskyc(Guid? id, string state, DateTime? fromDate = null, DateTime? toDate = null)
        {
            _logger.Information(LoggerMessages.GetCustomerskycExecutionStartedinService);
            var query = from customer in _customerContext.CustomerEntities.AsQueryable()
                        join aspnetusers in _customerContext.AspNetUsersEntities.AsQueryable()
                            on customer.UserId.ToString() equals aspnetusers.Id
                        where customer.Role != CommonConstants.Admin
                              && (customer.Status == RecordStatus.Active || customer.Status == RecordStatus.Inactive)
                              && (id.HasValue && id != Guid.Empty ? customer.Id == id : true)
                              && (state != null && state.ToLower() != "all" ? state.ToLower() == customer.State.ToLower() : true)
                              && (fromDate.HasValue ? customer.CreatedDate.Value.Date >= fromDate.Value.Date : true)
                              && (toDate.HasValue ? customer.CreatedDate.Value.Date <= toDate.Value.Date : true)
                        orderby customer.CreatedDate descending
                        select new ViewModels.Customer
                        {
                            Id = customer.Id,
                            CustomerId = customer.Reference,
                            BusinessORPersonalName = customer.AccountType == "Business" ? customer.BusinessName : customer.FullName,
                            UserName = customer.UserName,
                            Country = customer.Country,
                            PhoneNumber = customer.PhoneCode + customer.PhoneNo,
                            Email = customer.Email,
                            PhoneVerified = aspnetusers.PhoneNumberConfirmed ? "Yes" : "No",
                            EmailVerIfied = aspnetusers.EmailConfirmed == true ? "Yes" : "No",
                            KYCORKYBVerified = customer.KYCState,
                            AccountType = customer.AccountType,
                            Reference = customer.Reference,
                            RegistrationDate = customer.CreatedDate,
                            State = customer.State,
                            ApprovedDate = customer.ModifiedDate,
                            ReasonForRejection = customer.Remarks,
                            commissionTier = customer.MemberShipType,
                            Role = customer.Role,
                            AMLStatus = customer.AMLStatus,
                            CustomerSubStatus = (customer.State.ToLower() != "approved" && customer.State.ToLower() != "registered")
                                ? _customerContext.statusHistories
                                    .Where(a => a.TypeId == customer.Id)
                                    .OrderByDescending(a => a.CreatedDate)
                                    .Select(a => a.CustomerSubStatus)
                                    .FirstOrDefault()
                                : null,
                            ReKyc = customer.ReKYC,
                            PooledAccount = customer.PooledAccount,
                            PaymentStatus = customer.PaymentStatus,
                            DocumentState = customer.DocumentState
                        };

            return await Task.FromResult(query.AsQueryable());
        }

        private void DecryptFilters(IList<IFilterDescriptor> filters)
        {
            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    if (filter is FilterDescriptor descriptor)
                    {
                        string field = descriptor.Member?.ToLower();
                        if ((field == "email" || field == "phonenumber") && descriptor.Value is string encrypted)
                        {
                            try
                            {
                                descriptor.Value = AesEncryptDecrypt.DecryptString(encrypted);
                            }
                            catch (Exception ex)
                            {
                                _logger.Warning($"Failed to decrypt {field}: {ex.Message}");
                            }
                        }
                    }
                    else if (filter is CompositeFilterDescriptor composite)
                    {
                        DecryptFilters(composite.FilterDescriptors);
                    }
                }
            }

        }

        public static decimal SetFiat(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                var v1 = value.ToString().Split('.')[0];
                var v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 2 ? v2.Remove(2) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }

            return value;
        }

        public async Task<List<UserNames<Guid?>>> GetuserName(bool isAdmin, string? name, string state)
        {
            _logger.Information(LoggerMessages.GetuserNameExecutionStartedInService/*, email*/, name);
            List<UserNames<Guid?>> userNames = new();
            var onlyApproved = string.Equals(state, "approved", StringComparison.OrdinalIgnoreCase);
            if (isAdmin)
            {
                userNames = (from customer in _customerContext.CustomerEntities
                             join role in _customerContext.RolesEntities
                             on customer.RoleId equals role.Id
                             where customer.Role != null && customer.Role.ToLower() == "admin" &&
                             customer.Status == RecordStatus.Active
                             && (!onlyApproved || customer.State == state)
                             select new UserNames<Guid?>()
                             {
                                 Name = customer.UserName,
                                 Id = customer.Id
                             }).ToList();
            }
            else
            {
                if (onlyApproved && (string.IsNullOrEmpty(name) || name == "null"))
                {
                    _logger.Information("Approved lookup with null name — returning empty list.");
                    return new List<UserNames<Guid?>>();
                }

                if (name != "null")
                {
                    userNames = await _customerContext.CustomerEntities.Where(x => (!onlyApproved || x.State == state)
                    && (x.FullName != null && x.FullName.Contains(name)) || (x.UserName != null && x.UserName.Contains(name))
                    || (x.Reference != null && x.Reference.Contains(name))).Select(x => new UserNames<Guid?>()
                    {
                        Id = x.Id,
                        Name = x.FullName,
                        Recorder = 2,
                        IsPersonal = x.AccountType.ToLower() == "personal" ? true : false,
                        Reference = x.Reference,
                        Email = x.Email
                    }).ToListAsync();
                }
                if (userNames == null)
                {
                    userNames = new List<UserNames<Guid?>>();
                }

                userNames?.Add(new UserNames<Guid?>()
                {
                    Id = Guid.Empty,
                    Email = CommonConstants.All,
                    Name = CommonConstants.All,
                    Recorder = 1
                });
            }

            _logger.Information(LoggerMessages.GetuserNameExecutionCompletedInService);
            return userNames.DistinctBy(k => k.Id).OrderBy(k => k.Recorder).ToList();
        }

        public async Task<CustomerState> StateUpdate(CustomerState customerStatusVm, Guid id)
        {
            _logger.Information(LoggerMessages.StateUpdateExecutionStartedInService, customerStatusVm);
            var customer = await _customerContext.CustomerEntities.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (customer != null)
            {
                if (customer.Role == CustomerConstants.Employee && customer.State == CustomerConstants.Approved)
                {
                    throw new DomainException(LoggerMessages.Employeeaccountcannotchangestate);
                }
                string customerOldStatus = customer.State ?? string.Empty;
                var aspuser = _customerContext.AspNetUsersEntities.Where(k => k.Id == customer.UserId.ToString()).Select(a => new VerificationS() { IsEmail = a.EmailConfirmed, IsPhone = a.PhoneNumberConfirmed }).FirstOrDefault();

                var registrationProcess = GetConfiguration("Registration Process");
                var req = JsonConvert.DeserializeObject<RegistrationProcess>(registrationProcess);
                if (customerStatusVm?.State?.ToLower() == "approved" && (req?.IsInitialKycRequired == true && (customer.KYCState?.ToLower() != CommonConstants.Approved.ToLower() || (customer.KYCState == null)) || aspuser?.IsEmail != true || aspuser.IsPhone != true))
                {
                    throw new DomainException(LoggerMessages.VerficationsNotVerfied);
                }

                if (customerStatusVm?.State?.ToLower() == "approved")
                {
                    var cases = await _customerContext.caseEntity
                   .Where(c => c.CustomerId == id)
                   .ToListAsync();
                    if (cases.Any(x => x.State != "Approved"))
                    {
                        throw new DomainException(LoggerMessages.CasesNotApproved);
                    }
                }
                if (customer != null && customerStatusVm != null) customer.State = customerStatusVm.State;
                if (customer != null && customerStatusVm != null) customer.Remarks = customerStatusVm.Remarks;
                if (customer?.State?.ToLower() == "rejected" || customer?.State?.ToLower() == "closed")
                {
                    customer.ModifiedDate = DateTime.UtcNow;
                    customer.Remarks = customerStatusVm?.Remarks;
                    customer.Status = RecordStatus.Inactive;

                    _customerContext.Database.ExecuteSqlRaw(
                        "UPDATE asp SET asp.LockoutEnabled = 0, ModifiedDate = GetDate() " +
                        "FROM Member.Customer mm " +
                        "JOIN AspNetUsers asp ON mm.UserId = asp.Id " +
                        "WHERE mm.Id = @CustomerId",
                        new SqlParameter("@CustomerId", customer.Id)
                    );
                    EmailNotifications.NotificationServiceBus(customer.Id, customer.Id, CustomerConstants.Customer, CustomerConstants.Customer, customer?.State, _configuration, _logger);
                    await Nofitications.SendNofitications(customer.Id, "Customer", $"Unfortunately, your Account verification has been {customer?.State}.Please Contact Support Team", "Account", "Customer");
                }

                if (customer?.State?.ToLower() == "under review")
                {
                    customer.Status = RecordStatus.Active;
                    _customerContext.Database.ExecuteSqlRaw(
                        "UPDATE asp SET asp.LockoutEnabled = 1, ModifiedDate = NULL " +
                        "FROM Member.Customer mm " +
                        "JOIN AspNetUsers asp ON mm.UserId = asp.Id " +
                        "WHERE mm.Id = @CustomerId",
                        new SqlParameter("@CustomerId", customer.Id)
                    );
                    EmailNotifications.NotificationServiceBus(customer.Id, customer.Id, CustomerConstants.Customer, CustomerConstants.Customer, customer?.State, _configuration, _logger);
                    await Nofitications.SendNofitications(customer.Id, "Customer", $"Your Account verification is currently under review. You will be notified once it is approved", "Account", "Customer");
                }
                if (customer != null && customerStatusVm?.State?.ToLower() == "approved")
                {

                    customer.ModifiedDate = DateTime.UtcNow;
                    customer.Status = RecordStatus.Active;
                    customer.Theme = CommonConnection.AppTheme != null ? CommonConnection.AppTheme : null;
                    customer.PooledAccount = CommonConnection.PooledAccount != null ? CommonConnection.PooledAccount : null;

                    EmailNotifications.NotificationServiceBus(customer.Id, customer.Id, CustomerConstants.Customer, CustomerConstants.Customer, customer?.State, _configuration, _logger);
                    await Nofitications.SendNofitications(customer.Id, "Customer", $"Your Account verification has been successfully approved.", "Account", "Customer");

                }
                _customerContext.CustomerEntities.Update(customer);

                Customer.Entities.StatusHistory saveStatusHistory = SaveCustomerStatusHistory(customer, customerStatusVm, customerOldStatus);
                await _customerContext.SaveChangesAsync();

                var res = JsonConvert.DeserializeObject<CustomerSubStatus>(CommonConnection.CustomerStatus);
                if (Convert.ToBoolean(res.CustomerStatus) == true)
                {
                    await CustomerNotification(saveStatusHistory, customer);
                }

                #region Servicebus code
                if (req.IsWalletsRequired == true)
                {
                    await FillVaultCreation(customerStatusVm, customer);
                }
                #endregion Servicebus code


                //if (string.IsNullOrEmpty(customer.SenderId))
                //    await MestaSenderCreation(customer);

                await _auditLogInsertion.InsertAuditLog(customer.Id, CustomerConstants.Customer, CustomerConstants.StateChange, "", "", customerStatusVm.Metadata, JsonConvert.SerializeObject(customerStatusVm), "Customer state", customer.Id, _logger, _configuration);
            }
            _logger.Information(LoggerMessages.StateUpdateExecutionCompletedInService);
            return customerStatusVm;
        }

        private async Task MestaSenderCreation(CustomerEntity customers)
        {
            MestaProviders? mestaProvider = JsonConvert.DeserializeObject<MestaProviders>(CommonConnection.IsMestaProvider);
            if (mestaProvider?.IsMestaProvider == true)
            {
                SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("MestaSenderCreation:ServiceBusPublisher").Value, _configuration.GetSection("MestaSenderCreation:ServiceBusTopic").Value);
                await sender.SendMessage(customers.Id);
            }
        }

        public async Task<Verification> GetVerificationFields(Guid customerId)
        {
            return await (from customer in _customerContext.CustomerEntities.AsQueryable()
                          join aspnetusers in _customerContext.AspNetUsersEntities.AsQueryable()
                          on customer.UserId.ToString() equals aspnetusers.Id
                          where customer.Id == customerId
                          select new Verification()
                          {
                              CustomerId = customer.Id,
                              IsEmailverified = aspnetusers.EmailConfirmed,
                              IsKyc = customer.KYCState != null ? (customer.KYCState.ToLower() == CommonConstants.Approved.ToLower() ? true : false) : null,
                              IsPhoneverified = aspnetusers.PhoneNumberConfirmed,
                          }).FirstOrDefaultAsync();
        }

        public async Task<bool> Verifications(Guid id, string type)
        {
            _logger.Information(LoggerMessages.VerificationExecutionStartedInService);

            var customers = await (from customer in _customerContext.CustomerEntities.AsQueryable()
                                   join asp in _customerContext.AspNetUsersEntities.AsQueryable()
                                   on customer.UserId.ToString() equals asp.Id
                                   where customer.Id == id
                                   select new { customer, asp.PhoneNumberConfirmed, asp.EmailConfirmed }).FirstOrDefaultAsync();

            if (customers != null)
            {
                if (type.ToLower() == CommonConstants.Phone.ToLower())
                {
                    updateisPhoneVerified(true, customers.customer.UserId/*, verification.modifiedby*/);
                    if (!customers.PhoneNumberConfirmed)
                    {
                        SaveStatusHistory(CommonConstants.Phone, CommonConstants.Registered, CommonConstants.Registered, customers.customer.Id/*, verification*/, CommonConstants.PhoneVerificationDone);
                    }
                    await PhoneVerificationValutCreation(customers.customer);
                }
                if (type.ToLower() == CommonConstants.Email.ToLower())
                {
                    updateisEmailVerification(id, true, customers.customer.UserId/*, verification.modifiedby*/);
                    if (customers.EmailConfirmed != true)
                    {
                        SaveStatusHistory(CommonConstants.Email, CommonConstants.Registered, CommonConstants.Registered, customers.customer.Id/*, verification*/, CommonConstants.EmailVerificationDone);
                    }
                    //_auditLogInsertion.InsertAuditLog(customers.customer.UserId, CustomerConstants.Customer, CustomerConstants.IsEmailVerified, "", "", buyTransaction.Metadata, JsonConvert.SerializeObject(buyTransaction), "Customer Email", customers.customer.Id, _logger, _configuration);

                }
            }
            _logger.Information(LoggerMessages.VerificationExecutionCompletedInService);

            return true;
        }
        public async Task<bool> PhoneVerificationValutCreation(CustomerEntity customer)
        {
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.RegistrationProcess).Select(c => c.ValueorJson).FirstOrDefault();
            var result = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
            if (result.IsInitialVaultRequired == true)
            {
                customer.PooledAccount = CommonConnection.PooledAccount;
                _customerContext.CustomerEntities.Update(customer);
                await _customerContext.SaveChangesAsync();
            }
            if (result.IsPhNoApprovalRequired == true)
            {
                if ((result != null && result.IsApprovalRequireWhileSignup == false && result.IsInitialVaultRequired == true && result.IsPhNoApprovalRequired == true) && customer != null && customer.State.ToLower() == "approved" && string.IsNullOrEmpty(customer.VaultAccountId) && customer.AccountType.ToLower() != CommonConstants.Employee.ToLower())
                {
                    Verification verification = new Verification();
                    verification.CustomerId = customer.Id;
                    verification.IsRegister = true;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                    await sender.SendMessage(verification);
                }
            }
            return true;
        }
        public async Task<PersonalProfile> UpdateCustomerProfile(PersonalProfile customerVM, Guid customerId)
        {
            DecryptCustomerProfile(customerVM);
            _logger.Information(LoggerMessages.CustomerProfileExecutionStartedInService, customerVM);
            var data = await _customerContext.CustomerEntities.Where(x => x.Id == customerVM.Id).FirstOrDefaultAsync();
            if (data != null)
            {
                data.FirstName = customerVM.FirstName;
                data.LastName = customerVM.LastName;
                data.PhoneNo = customerVM.PhoneNumber;
                data.PhoneCode = customerVM.PhoneCode;
                data.FullName = customerVM.FullName;

                _customerContext.CustomerEntities.Update(data);
                _customerContext.SaveChanges();
            }
            _logger.Information(LoggerMessages.CustomerProfileExecutionCompleted);
            return customerVM;
        }

        private static void DecryptCustomerProfile(PersonalProfile customerVM)
        {
            customerVM.PhoneCode = customerVM.PhoneCode != null ? AesEncryptDecrypt.DecryptString(customerVM.PhoneCode) : null;
            customerVM.PhoneNumber = customerVM.PhoneNumber != null ? AesEncryptDecrypt.DecryptString(customerVM.PhoneNumber) : null;
        }

        public async Task<AdminProfile> GetCustomerProfile(Guid id)
        {
            _logger.Information(LoggerMessages.CustomerProfileExecutionStartedInService, id);
            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);
            var customerVM = await _customerContext.CustomerEntities.Where(x => x.Id == id).Select(data => new AdminProfile
            {
                Id = data.Id,
                FirstName = data.FirstName,
                LastName = data.LastName,
                PhoneNumber = data.PhoneNo != null ? AesEncryptDecrypt.EncryptString(data.PhoneNo) : null,
                PhoneCode = data.PhoneCode != null ? AesEncryptDecrypt.EncryptString(data.PhoneCode) : null,
                Email = data.Email != null ? AesEncryptDecrypt.EncryptString(data.Email) : null,
                UserName = data.UserName != null ? AesEncryptDecrypt.EncryptString(data.UserName) : null,
                Image = data.ProfilePic,
                State = data.State,
                Gender = data.Gender,
                DOB = data.DOB,
                AccountType = data.AccountType,
                FullName = data.FullName,
                Country = data.Country,
                Reference = data.Reference != null ? AesEncryptDecrypt.EncryptString(data.Reference) : null,
                CreatedDate = data.CreatedDate,
                KycStatus = data.KYCState,
                ReferralCommission = data.ReferralPercentage,
                ReferralCode = data.ReferralCode,
                IsPoliticallyExposed = data.ISTp == null ? false : data.ISTp,
                PooledAccount = data.PooledAccount,
                ReferralLink = data.ReferralLink,
                IsShowReferral = res.IsShowReferral??false
            }).FirstOrDefaultAsync();

            if (customerVM?.ReferralCode != null)
            {
                customerVM.CustomerReferralFullName = await _customerContext.CustomerEntities.Where(x => x.Reference == customerVM.ReferralCode).Select(x => x.FullName).FirstOrDefaultAsync();
            }

            if (customerVM == null)
            {
                _logger.Warning("Customer profile not found for ID: {CustomerId}", id);
                return new AdminProfile();
            }

            _logger.Information(LoggerMessages.CustomerProfileExecutionCompleted);
            return customerVM;
        }





        public string GetConfiguration(string type)
        {
            _logger.Information(LoggerMessages.AdminAppsExecutionStarted);
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == type).Select(c => c.ValueorJson).FirstOrDefault();
            return configQuery ?? string.Empty;
        }

        public string VerifyEmail(Guid customerId)
        {
            var customer = _customerContext.CustomerEntities.Where(c => c.Id == customerId).FirstOrDefault();
            var configValue = _customerContext.configurationEntities
                .Where(x => x.Name == "RateLimit")
                .Select(x => x.Value)
                .FirstOrDefault();
            if (string.IsNullOrWhiteSpace(configValue))
            {
                throw new DomainException("RateLimit configuration not found.");
            }
            var rateLimitConfig = JsonConvert.DeserializeObject<RateLimitConfig>(configValue);
            if (rateLimitConfig == null)
            {
                throw new DomainException("Invalid RateLimit configuration format.");
            }

            var emailverfiecation = _customerContext.AspNetUsersEntities.Where(x => x.Id == customer.UserId.ToString()).FirstOrDefault();
            if (emailverfiecation != null && emailverfiecation?.EmailConfirmed == true)
            {
                throw new DomainException("Email already verified.");
            }



            var supportEmailConfigJson = EnvConfiguration.GetENVConfiguration.config
     .Where(c => c.Name == "MetafConfiguration")
     .Select(c => c.ValueorJson)   // ✅ get JSON string
     .FirstOrDefault();

            var emailConfig = JsonConvert.DeserializeObject<RateLimitConfig>(supportEmailConfigJson);

            int currentAttempts = customer.MaxEmailVerificationAttempts.GetValueOrDefault();

            if (currentAttempts >= rateLimitConfig.emailVerificationLimit)
            {
                throw new DomainException(
                    $"You have reached the maximum number of verification attempts. Please contact Administrator {emailConfig.SupportEmail}"
                );
            }


            customer.MaxEmailVerificationAttempts = currentAttempts + 1;
            _customerContext.Update(customer);
            _customerContext.SaveChanges();

            if (customer != null)
            {
                RestResponse response = TokenGenerationAPI.GenerateAuth0Token();
                if (response.IsSuccessful)
                {
                    AuthoBarrerToken? token = JsonConvert.DeserializeObject<AuthoBarrerToken>(response.Content);
                    VerifyEmail verify = new VerifyEmail();
                    verify.user_id = "auth0|" + customer.UserId.ToString();
                    string output1 = JsonConvert.SerializeObject(verify);
                    var client1 = new RestClient(CommonConnection.Authority + "api/v2/jobs/verification-email");
                    var request1 = new RestRequest();
                    request1.Method = Method.Post;
                    request1.AddHeader("content-type", "application/json");
                    request1.AddHeader("authorization", "Bearer " + token.access_token);
                    request1.AddParameter("application/json", output1, ParameterType.RequestBody);
                    RestResponse response1 = client1.Execute(request1);
                    if (response1.IsSuccessful)
                    {
                        VerifyEmailResponce? verifyEmailResponce = JsonConvert.DeserializeObject<VerifyEmailResponce>(response.Content);
                        _logger.Information($"VerifyEmail Email Sent");
                        return verifyEmailResponce?.id ?? string.Empty;
                    }
                    else
                    {
                        VerifyEmailValidation? verifyEmailValidation = JsonConvert.DeserializeObject<VerifyEmailValidation>(response1.Content);
                        throw new DomainException(verifyEmailValidation?.message ?? CustomerConstants.Error_Occured_during_email_verification);
                    }
                }
                else
                {
                    _logger.Information($"VerifyEmail Email Failed");
                    return $"VerifyEmail Email Failed";
                }
            }
            else
            {
                throw new DomainException("There is no Account Found");
            }
        }




        public async Task<Referral> VerifyReferralCode(ReferralCode referralCode, Guid customerId)
        {

            referralCode.Code = !string.IsNullOrEmpty(referralCode.Code) ? AesEncryptDecrypt.DecryptString(referralCode.Code) : null;

            var membership = _customerContext.CustomerEntities.FirstOrDefault(x => x.Reference == referralCode.Code);
            TeamInvitesEntity teamInvites = new();

            if (membership == null)
                throw new DomainException(CustomerConstants.InvalidCode);
            if (membership.State != CustomerConstants.Approved)
            {
                throw new DomainException($"Referral code update is not allowed because the account is {membership.State}.");
            }


            var employee = await _customerContext.CustomerEntities.FirstOrDefaultAsync(x => x.Id == customerId);
            if (employee != null)
            {
                teamInvites = await _customerContext.TeamInvitesEntities.Where(x => x.Email == employee.Email && x.CustomerId == membership.Id).FirstOrDefaultAsync();
            }

            var referral = new Referral
            {
                Id = membership.Id,
                Name = !string.IsNullOrEmpty(membership.FullName) ? AesEncryptDecrypt.EncryptString(membership.FullName) : null,
                Type = teamInvites != null ? CustomerConstants.Employee : string.Empty,
                FirstName = teamInvites != null && !string.IsNullOrEmpty(teamInvites.FirstName) ? AesEncryptDecrypt.EncryptString(teamInvites.FirstName) : null,
                LastName = teamInvites != null && !string.IsNullOrEmpty(teamInvites.LastName) ? AesEncryptDecrypt.EncryptString(teamInvites.LastName) : null,
                PhoneCode = teamInvites != null && !string.IsNullOrEmpty(teamInvites.PhoneCode) ? AesEncryptDecrypt.EncryptString(teamInvites.PhoneCode) : null,
                PhoneNo = teamInvites != null && !string.IsNullOrEmpty(teamInvites.PhoneNo) ? AesEncryptDecrypt.EncryptString(teamInvites.PhoneNo) : null,
            };

            return referral;
        }

        public CustomerScreensVm CustomerHomeScreens(Guid customerId)
        {
            var customerScreensVm = new CustomerScreensVm
            {
                BaseCurrency = CommonConstants.USD,
                Crypto = new CryptoViewModel
                {
                    BaseCurrency = CommonConstants.USD
                },
                Cards = new Common.ViewModel.CardModel
                {
                    BaseCurrency = CommonConstants.USD
                },
                Accounts = new AccountsViewModel
                {
                    BaseCurrency = CommonConstants.USD
                },
                Payments = new PaymentsModel
                {
                    BaseCurrency = CommonConstants.USD
                },
                Vaults = new VaultsViewModel
                {
                    BaseCurrency = CommonConstants.USD
                }
            };

            decimal totalAmount = 0;
            decimal cryptoTotal = 0;
            decimal cardsTotal = 0;
            decimal accountsTotal = 0;
            decimal paymentsTotal = 0;
            decimal vaultsTotal = 0;

            var customerWallets = _customerContext.CustomerWallets.Where(x => x.CustomerId == customerId).ToList();

            var cryptoCoins = customerWallets.Select(p => p.Currency).ToList();

            var exchangeRatesDict = _exchangeRates.GeCryproRates(cryptoCoins).Result;


            var bankItems = customerWallets.Where(item => item != null && item.Type != null && item.Type.ToLower() == "banks").ToList();
            var cryptoItems = customerWallets.Where(item => item.CurrencyType != null && item.CurrencyType.ToLower() == WalletConstant.Crypto.ToLower()).ToList();
            var cardItems = customerWallets.Where(item => item.Type != null && item.Type.ToLower() == "cards").ToList();

            decimal? bankTotal = bankItems.Sum(item =>
                _currencyConversion.CurrencyConverters(item.Currency, CommonConnection.BaseCurrency, item.Amount) ?? 0.0M);
            accountsTotal += bankTotal ?? 0.0M;
            totalAmount += bankTotal ?? 0.0M;
            decimal? cryptoTotalAmount = 0.0m;
            decimal? oneCoinValueinUSDT = 0.0m;
            foreach (var detail in cryptoItems)
            {
                oneCoinValueinUSDT = detail.Currency != null ? exchangeRatesDict[detail.Currency] : 0.0m;
                var amountInUSDT = oneCoinValueinUSDT * (detail.Amount ?? 0);
                cryptoTotalAmount += amountInUSDT;
            }
            //decimal? cryptoTotalAmount = cryptoItems.Sum(item => (exchangeRatesDict[item.Currency]) * item.Amount);
            cryptoTotal += SetFiat(cryptoTotalAmount ?? 0.0M);
            totalAmount += cryptoTotalAmount ?? 0.0M;

            decimal? cardTotalAmount = 0.0M;

            if (cardItems.Any())
            {
                decimal? oneCoinValueEURinUSD = _currencyConversion.CurrencyConverterSecondAPI("EUR", "USD", 1, _cache);
                decimal oneCoinValueUSDinEUR = SetFiat(Convert.ToDecimal(1 / oneCoinValueEURinUSD));

                var memberwalletsinEUR = cardItems.Where(a => a.Currency?.ToUpper() == "EUR").Select(a => a.Amount).Sum();
                var memberwalletsinUSD = cardItems.Where(a => a.Currency?.ToUpper() == "USD").Select(a => a.Amount).Sum();

                decimal? walletAmountInEURUSDConverstion = memberwalletsinEUR * oneCoinValueEURinUSD;
                decimal? walletAmountInUSD = memberwalletsinUSD;
                //decimal? walletAmountInUSDEURConverstion = memberwalletsinUSD * oneCoinValueUSDinEUR;
                //decimal? walletAmountInEUR = memberwalletsinEUR;

                cardTotalAmount += walletAmountInEURUSDConverstion + walletAmountInUSD;
            }

            cardsTotal += cardTotalAmount ?? 0.0M;
            totalAmount += cardTotalAmount ?? 0.0M;

            decimal? paymentsTotalAmount = cryptoItems.Sum(item =>
                _currencyConversion.CurrencyConverters(item.Currency, CommonConnection.BaseCurrency, item.Amount, _cache) ?? 0.0M);
            paymentsTotal += paymentsTotalAmount ?? 0.0M;
            totalAmount += paymentsTotalAmount ?? 0.0M;

            decimal? vaultsTotalAmount = cryptoItems.Sum(item =>
                _currencyConversion.CurrencyConverters(item.Currency, CommonConnection.BaseCurrency, item.Amount, _cache) ?? 0.0M);
            vaultsTotal += vaultsTotalAmount ?? 0.0M;
            totalAmount += vaultsTotalAmount ?? 0.0M;

            customerScreensVm.TotalAmount = totalAmount;
            customerScreensVm.Crypto.TotalAmount = cryptoTotal;
            customerScreensVm.Cards.TotalAmount = cardsTotal;
            customerScreensVm.Accounts.TotalAmount = accountsTotal;
            customerScreensVm.Payments.TotalAmount = paymentsTotal;
            customerScreensVm.Vaults.TotalAmount = vaultsTotal;

            var cryptoWallets = customerWallets.Where(x => !string.IsNullOrEmpty(x.Type) && x.Type.ToLower() == DashBoardLoggerConstants.exchange.ToLower()).ToList();
            customerScreensVm.Crypto.NoOfCoins = cryptoWallets.Count;
            customerScreensVm.Crypto.CryptoAmount = GetCurrencyInCrypto(DashBoardLoggerConstants.BTC, DashBoardLoggerConstants.USD, cryptoTotal);
            customerScreensVm.Crypto.CryptoCurrency = cryptoWallets.FirstOrDefault()?.Currency ?? CommonConstants.BTC;

            var cardWallets = customerWallets.Where(x => !string.IsNullOrEmpty(x.Type) && x.Type.ToLower() == DashBoardLoggerConstants.cards.ToLower()).ToList();
            customerScreensVm.Cards.NoOfCoins = cardWallets.Count;

            customerScreensVm.Accounts.CoinNames = string.Join(",", customerWallets.Where(c => !string.IsNullOrEmpty(c.Type) && c.Type.ToLower() == "bank").Select(x => x.Currency).Distinct());
            customerScreensVm.Accounts.NoOfCoins = customerWallets.Count(c => !string.IsNullOrEmpty(c.Type) && c.Type.ToLower() == "bank");

            var paymentWallets = customerWallets.Where(x => !string.IsNullOrEmpty(x.AppName) && x.AppName.ToLower() == DashBoardLoggerConstants.Payments.ToLower()).ToList();
            customerScreensVm.Payments.NoOfCoins = paymentWallets.Count;
            customerScreensVm.Vaults.CryptoAmount = GetCurrencyInCrypto(DashBoardLoggerConstants.BTC, DashBoardLoggerConstants.USD, cryptoTotal);
            return customerScreensVm;
        }

        public async Task<string> DeleteCustomer(Guid customerId)
        {
            var custWallet = await _customerContext.CustomerWallets.Where(a => a.CustomerId == customerId && a.Amount != 0).ToListAsync();
            if (custWallet.Count > 0)
            {
                var cardsWallet = custWallet.FirstOrDefault(a => a.Type?.ToLower() == "cards" && a.Amount != 0);
                if (cardsWallet != null)
                    throw new DomainException("Your cards wallet having amount, does not delete your account.");
                var exchangeWallet = custWallet.FirstOrDefault(a => a.Type?.ToLower() == "exchange" && a.Amount != 0);
                if (exchangeWallet != null)
                    throw new DomainException("Your exchange wallet having amount, does not delete your account.");
            }

            return "Success";
        }

        public IQueryable<ApprovedCustomersGridVM> GetApprovedCustomers(Guid customerId)
        {
            var approvedCustomers = (from cust in _customerContext.CustomerEntities
                                     join users in _customerContext.AspNetUsersEntities
                                     on cust.UserId.ToString() equals users.Id
                                     where (customerId != Guid.Empty ? cust.Id == customerId : true) && cust.State == CommonConstants.Approved
                                     select new ApprovedCustomersGridVM
                                     {
                                         Id = cust.Id,
                                         State = cust.State,
                                         Date = cust.CreatedDate,
                                         PhoneVeriffied = users.PhoneNumberConfirmed,
                                         AccountType = cust.AccountType == "Business" ? CommonConstants.Business : CommonConstants.Personal,
                                         CustomerId = cust.Reference,
                                     }).OrderByDescending(x => x.Date).AsQueryable();

            return approvedCustomers;
        }

        public async Task<IQueryable<ManageAccountRefferalGrid>> ManageAccountRefferals(string reference)
        {
            _logger.Information(LoggerMessages.ManageAccountRefferalsExecutionStarted, reference);
            var manageAccountRefferals = await Task.Run(() =>
            {
                return (from cust in _customerContext.CustomerEntities
                        where cust.ReferralCode == reference
                        select new ManageAccountRefferalGrid
                        {
                            CustomerName = cust.FullName,
                            ReferenceId = cust.Reference,
                        }).AsQueryable();
            });

            return manageAccountRefferals;
        }

        public async Task<string> customerCreation(string web3AccountId, string address)
        {
            _logger.Verbose(LoggerMessages.GetAuthorizationToken_Execution_Started);
            var customer = await _customerContext.CustomerEntities.Where(c => c.WalletAddress != null && c.WalletAddress.ToLower() == address.ToLower() && c.Web3AccountId == web3AccountId).FirstOrDefaultAsync();
            var wallets = await _customerContext.WalletConfigurationsEntities.ToListAsync();
            string? customerid = null;
            if (customer == null)
            {
                customer = await CustomerCreationByAddress(web3AccountId, address, wallets);
                await customerWalletsCreation(customer.Id, wallets, address);
                _logger.Information(LoggerMessages.AuthorizationToken_Execution_Completed);
                await addaddressinstream(address);
                customerid = AesEncryptDecrypt.EncryptString(customer.Id.ToString());
            }
            else
            {
                customerid = AesEncryptDecrypt.EncryptString(customer.Id.ToString());
            }
            return customerid ?? string.Empty;
        }




        private async Task<CustomerEntity> CustomerCreationByAddress(string web3AccountId, string address, List<WalletConfigurationsEntity> wallets)
        {
            CustomerEntity customerEntity = new CustomerEntity();
            AspNetUsersEntity usersEntity = new AspNetUsersEntity();
            var aspNetUsers = await _customerContext.AspNetUsersEntities.Where(c => c.UserName == web3AccountId).FirstOrDefaultAsync();
            if (aspNetUsers == null)
            {
                usersEntity.Id = Guid.NewGuid().ToString();
                usersEntity.Email = string.Empty;
                usersEntity.EmailConfirmed = true;
                usersEntity.LockoutEnabled = true;
                usersEntity.TwoFactorEnabled = true;
                usersEntity.PhoneNumberConfirmed = true;
                usersEntity.UserName = web3AccountId;
                _customerContext.AspNetUsersEntities.Add(usersEntity);
            }
            customerEntity.Id = Guid.NewGuid();
            customerEntity.UserName = string.Empty;
            customerEntity.UserId = aspNetUsers == null ? Guid.Parse(usersEntity.Id) : Guid.Parse(aspNetUsers.Id);
            customerEntity.FullName = string.Empty;
            customerEntity.WalletAddress = address;
            customerEntity.Email = string.Empty;
            customerEntity.UserName = string.Empty;
            customerEntity.Role = CustomerConstants.Personal;
            customerEntity.AccountType = CustomerConstants.Personal;
            customerEntity.CreatedDate = DateTime.UtcNow;
            customerEntity.Web3AccountId = web3AccountId;
            _customerContext.CustomerEntities.Add(customerEntity);
            await _customerContext.SaveChangesAsync();
            return customerEntity;
        }

        public async Task<string> addaddressinstream(string address)
        {
            _logger.Information(LoggerMessages.GetAuthorizationToken_Execution_Started);
            string id = GetStreamid();
            if (id != null)
            {
                using (var client = new HttpClient())
                {
                    var apikey = _configuration.GetSection("Web3ApiKey").Value;

                    var url = _configuration.GetSection("Web3Url").Value + $"streams/evm/{id}/address"; //coming in appsettings

                    client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
                    client.DefaultRequestHeaders.Add("X-API-Key", apikey);

                    var requestData = new
                    {
                        address = address
                    };

                    var json = System.Text.Json.JsonSerializer.Serialize(requestData);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        return "SuccesseFully";
                    }
                    else
                    {
                        return "UnSuccesseFully";
                    }
                }
            }
            return address;
        }

        public async Task customerWalletsCreation(Guid id, List<WalletConfigurationsEntity> wallets, string address)
        {
            var customerWalletMasterEntities = await _customerContext.customerWalletMasterEntities.Where(c => c.CustomerId == id).ToListAsync();

            var customers = await _customerContext.CustomerWallets.Where(c => c.CustomerId == id).ToListAsync();

            //var merchantEntity = new MerchantEntity()
            //{
            //    Id = Guid.NewGuid(),
            //    CustomerId = id,
            //    Name = "Default",
            //    VaultAccountId = "0",
            //    Status = RecordStatus.Active,
            //    State = "Approved",
            //    CreatedDate = DateTime.UtcNow,
            //    CreatedBy = "System",
            //    AppName = "Payments",
            //    IsDefault = true,
            //};
            //_customerContext.MerchantEntities.Add(merchantEntity);

            int recorder = 0;
            var customerWalletMasters = new List<CustomerWalletMasterEntity>();
            foreach (var item in wallets)
            {
                if (!customerWalletMasterEntities.Any(c => c.Currency == item.WalletCode && c.CurrencyCode == item.WalletCode))
                {
                    recorder += 1;
                    var customerWalletMaster = new CustomerWalletMasterEntity
                    {
                        Id = Guid.NewGuid(),
                        CustomerId = id,
                        Currency = item.WalletCode,
                        CurrencyCode = item.WalletCode,
                        Type = item.CurrencyType,
                        Available = 0M,
                        Status = 1,
                        CreatedDate = DateTime.UtcNow,
                    };
                    customerWalletMasters.Add(customerWalletMaster);
                }
            }

            if (customerWalletMasters.Any())
            {
                _customerContext.customerWalletMasterEntities.AddRange(customerWalletMasters);
                await _customerContext.SaveChangesAsync();
            }

            var customerWallets = new List<CustomerWallet>();
            foreach (var item in wallets)
            {
                if (!customers.Any(c => c.Currency == item.WalletCode && c.Network == item.Network))
                {
                    var walletMasterId = _customerContext.customerWalletMasterEntities
                        .Where(c => c.CustomerId == id && c.Currency == item.WalletCode && c.CurrencyCode == item.WalletCode)
                        .Select(m => m.Id)
                        .FirstOrDefault();

                    var memberWalletEntity = new CustomerWallet
                    {
                        Id = Guid.NewGuid(),
                        CustomerId = id,
                        WalletId = walletMasterId,
                        Network = item.Network,
                        CoinNetworkId = item.CoinNetworkId,
                        AccNoOrCryptoAddress = address,
                        Amount = 0.0m,
                        ProductId = item.Id,
                        Currency = item.WalletCode,
                        Provider = item.Provider,
                        Status = RecordStatus.Active,
                        State = "Approved",
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = "System",
                        CurrencyType = "Crypto",
                        Logo = item.Logo,
                        Recorder = recorder,

                    };
                    customerWallets.Add(memberWalletEntity);
                }
            }
            if (customerWallets.Any())
            {
                _customerContext.CustomerWallets.AddRange(customerWallets);
                await _customerContext.SaveChangesAsync();
            }
        }

        public async Task<string> CustomerCurrencyUpdate(Guid customerId, string currency)
        {
            var customerData = await _customerContext.CustomerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                _customerContext.CustomerEntities.Update(customerData);
                _customerContext.SaveChanges();
                return "Customer currency Updated Sucessfully";
            }
            return "Customer currency Updated Failed";
        }

        public async Task<AddressInfoVM> PersonalInfo(Guid CustomerId)
        {
            var customer = await _customerContext.CustomerEntities.Where(c => c.Id == CustomerId)
            .Select(c => new AddressInfoVM
            {
                Email = c.Email,
                UserName = c.FirstName + "" + c.LastName,
                Mobilenumber = c.PhoneCode + " " + c.PhoneNo,
                Country = c.Country
            })
           .FirstOrDefaultAsync();

            return customer ?? new AddressInfoVM();

        }

        #region Credits

        public async Task<bool> SaveCustomerCredit(CustomerCredits customerCredits)
        {
            _logger.Information(WalletConstant.SaveCustomerCreditExecutionStartedInService, customerCredits);
            CustomerValidation(customerCredits);
            int count = customerCredits.CustomerId.Count;
            List<CustomerEntity> customerEntities = await _customerContext.CustomerEntities.Where(x => customerCredits.CustomerId.Contains(x.Id)).ToListAsync();
            if (customerEntities.Count > 0)
            {
                foreach (var customer in customerEntities)
                {
                    customer.ModifiedBy = customerCredits.ModifiedBy;
                    customer.ModifiedDate = DateTime.UtcNow;
                    _customerContext.Entry(customer).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    _customerContext.CustomerEntities.Update(customer);

                    CustomerAuditLogs(customerCredits, customer, count);
                }
                _customerContext.SaveChanges();
                _logger.Information(WalletConstant.CreditSavedSuccessfully);
            }
            return true;
        }

        public async Task<ReferralCodeModel> CustomerReferral(string referralCode)
        {
            ReferralCodeModel referralCodeModel = new ReferralCodeModel();
            var customerEntity = await _customerContext.CustomerEntities.Where(x => x.Reference == referralCode && x.State.ToLower() == "approved").FirstOrDefaultAsync();
            if (customerEntity != null)
            {
                referralCodeModel.IsValidReferral = true;
                referralCodeModel.CustomerName = customerEntity.FirstName + " " + customerEntity.LastName;
            }
            else
            {
                referralCodeModel.IsValidReferral = false;
            }
            return referralCodeModel;
        }

        public async Task<ReferralUpdate> CustomerUpdate(Guid customerId, string referralCode)
        {
            ReferralUpdate referral = new ReferralUpdate();
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.RegistrationProcess).Select(c => c.ValueorJson).FirstOrDefault();
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
            var isKycRequired = res.IsKycRequired;
            var isEmailApprovalRequired = res.IsEmailApprovalRequired;
            var isPhNoApprovalRequired = res.IsPhNoApprovalRequired;
            var isReferralRequired = res.IsReferralRequiredOrNot;

            var customerData = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customerData != null)
            {
                if (referralCode != "null" && !string.IsNullOrEmpty(referralCode))
                {
                    var customerReferralData = await _customerContext.CustomerEntities.Where(x => x.Reference == referralCode && x.State.ToLower() == "approved").FirstOrDefaultAsync();

                    if (customerReferralData != null)
                    {
                        customerData.ReferralCode = customerReferralData.Id.ToString();
                    }
                    else
                    {
                        throw new DomainException(CommonConstants.PleaseProvideValidReferralCode);
                    }
                }
                FillModel2Entity(referral, customerData);
                _customerContext.CustomerEntities.Update(customerData);
                await _customerContext.SaveChangesAsync();

                if (isReferralRequired && !isKycRequired && !isEmailApprovalRequired && !isPhNoApprovalRequired)
                {
                    Verification verification = new Verification();
                    verification.CustomerId = customerData.Id;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                    await sender.SendMessage(verification);
                }
            }
            return referral;
        }

        public async Task<string> MyReferralCode(Guid customerId)
        {
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null)
            {
                return customer.Reference;
            }
            throw new DomainException("Customer not found.");
        }

        public async Task<IQueryable<Referrals>> Referrals(Guid customerId, Guid? referralId = null)
        {
            IQueryable<Referrals> referralsList = Enumerable.Empty<Referrals>().AsQueryable();
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null)
            {
                var referralsQuery = _customerContext.CustomerEntities
                                              .Where(x => x.ReferralCustomerId == customer.Id)
                                              .Select(referral => new Referrals
                                              {
                                                  Id = referral.Id,
                                                  FullName = referral.FullName,
                                                  Username = referral.UserName,
                                                  PhoneNo = referral.PhoneNo,
                                                  CustomerId = referral.Reference,
                                                  Email = referral.Email,
                                                  Date = referral.CreatedDate,
                                                  PhoneCode = referral.PhoneCode
                                              })
                                              .OrderByDescending(x => x.Date).AsQueryable();

                if (referralId.HasValue && referralId != null && referralId != Guid.Empty)
                {
                    referralsQuery = referralsQuery.Where(x => x.Id == referralId);
                }

                return referralsQuery;
            }
            return referralsList;
        }

        public async Task<CustomerCreditVM> GetCustomerCredit(Guid customerId)
        {
            _logger.Error(WalletConstant.GetCustomerCreditExecutionStartedInService, customerId);
            return await _customerContext.CustomerEntities.Where(a => a.Id == customerId).Select(a => new CustomerCreditVM()
            {
                CutsomerId = a.Id,
            }).FirstOrDefaultAsync();
        }

        public async Task<bool> SaveCredits(SaveCreditsVM saveCreditsVM)
        {
            _logger.Error(WalletConstant.SaveCreditExecutionStartedInService, saveCreditsVM);
            var credits = await _customerContext.CustomerEntities.Where(a => a.Id == saveCreditsVM.Id).FirstOrDefaultAsync();
            if (credits != null)
            {
                credits.ModifiedBy = saveCreditsVM.ModifiedBy;
                credits.ModifiedDate = DateTime.UtcNow;
                _customerContext.CustomerEntities.Update(credits);

                await _customerContext.SaveChangesAsync();
            }
            else
            {
                return false;
            }
            return true;
        }

        public async Task<List<CustomerAuditLogs>> GetCustomerCreditLogs(Guid id)
        {
            _logger.Information(WalletConstant.GetCustomerCreditLogsExecutionStartedInService, id);
            List<CustomerAuditLogs> customerAuditLogs = await (from status in _customerContext.statusHistories.AsQueryable()
                                                               where status.TypeId == id && status.Type == "Customer Credit"
                                                               select new CustomerAuditLogs()
                                                               {
                                                                   id = status.ID,
                                                                   CustomerId = status.TypeId,
                                                                   Remarks = status.Remarks,
                                                                   Date = status.CreatedDate,
                                                               }).OrderByDescending(x => x.Date).ToListAsync();
            return customerAuditLogs;
        }

        #endregion Credits

        #endregion Used

        #region PrivateMethods

        private static void SaveUserDecryptMethod(UserRoles model)
        {
            model.Email = model.Email != null ? AesEncryptDecrypt.DecryptString(model.Email) : null;
            model.PhoneNumber = model.PhoneNumber != null ? AesEncryptDecrypt.DecryptString(model.PhoneNumber) : null;
            model.FirstName = model.FirstName != null ? AesEncryptDecrypt.DecryptString(model.FirstName) : null;
            model.LastName = model.LastName != null ? AesEncryptDecrypt.DecryptString(model.LastName) : null;
            model.UserName = model.UserName != null ? AesEncryptDecrypt.DecryptString(model.UserName) : null;
            model.CreatedBy = model.CreatedBy != null ? AesEncryptDecrypt.DecryptString(model.CreatedBy) : null;
            model.ModifiedBy = model.ModifiedBy != null ? AesEncryptDecrypt.DecryptString(model.ModifiedBy) : null;
        }

        private void InsertASPnetUserClaims(UserRoles model)
        {
            string encryptedemail = AesEncryptDecrypt.EncryptClaims(model.Email);
            string role = AesEncryptDecrypt.EncryptClaims("Admin");
            string custid = AesEncryptDecrypt.EncryptClaims(model.Id.ToString());

            AspNetUserClaimsEntity userClaims = new AspNetUserClaimsEntity();
            userClaims.UserId = model.UserId;
            userClaims.ClaimValue = custid;
            userClaims.ClaimType = "idc";
            _customerContext.Entry(userClaims).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(userClaims);

            AspNetUserClaimsEntity userClaim = new AspNetUserClaimsEntity();
            userClaim.UserId = model.UserId;
            userClaim.ClaimValue = role;
            userClaim.ClaimType = "idr";
            _customerContext.Entry(userClaim).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(userClaim);

            AspNetUserClaimsEntity eUserClaim = new AspNetUserClaimsEntity();
            eUserClaim.UserId = model.UserId;
            eUserClaim.ClaimValue = encryptedemail;
            eUserClaim.ClaimType = "ecode";
            _customerContext.Entry(eUserClaim).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(eUserClaim);

            AspNetUserClaimsEntity UserClaim1 = new AspNetUserClaimsEntity();
            UserClaim1.UserId = model.UserId;
            UserClaim1.ClaimValue = "false";
            UserClaim1.ClaimType = "TwoFactorEnabled";
            _customerContext.Entry(UserClaim1).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(UserClaim1);
            _customerContext.SaveChanges();
        }
        private List<AspNetUserClaimsEntity> InsertASPnetUserClaims(UserRoleVm model)
        {
            List<AspNetUserClaimsEntity> claims = new();
            string encryptedemail = AesEncryptDecrypt.EncryptString(model.Email);
            string role = AesEncryptDecrypt.EncryptString("Personal");
            string custid = AesEncryptDecrypt.EncryptString(model.Id.ToString());

            AspNetUserClaimsEntity userClaims = new AspNetUserClaimsEntity();
            userClaims.UserId = model.UserId;
            userClaims.ClaimValue = custid;
            userClaims.ClaimType = "idc";
            claims.Add(userClaims);

            AspNetUserClaimsEntity userClaim = new AspNetUserClaimsEntity();
            userClaim.UserId = model.UserId;
            userClaim.ClaimValue = role;
            userClaim.ClaimType = "idr";
            claims.Add(userClaim);

            AspNetUserClaimsEntity eUserClaim = new AspNetUserClaimsEntity();
            eUserClaim.UserId = model.UserId;
            eUserClaim.ClaimValue = encryptedemail;
            eUserClaim.ClaimType = "ecode";
            claims.Add(eUserClaim);

            AspNetUserClaimsEntity UserClaim1 = new AspNetUserClaimsEntity();
            UserClaim1.UserId = model.UserId;
            UserClaim1.ClaimValue = encryptedemail;
            UserClaim1.ClaimType = "idcr";
            claims.Add(UserClaim1);
            return claims;
        }

        private void ResetPassWord(string email)
        {
            ResetPassword resetPassword = new ResetPassword();

            resetPassword.client_id = CommonConnection.Aut0_Client_id;
            resetPassword.connection = CommonConnection.Aut0_Connection;
            resetPassword.email = email;

            string output = JsonConvert.SerializeObject(resetPassword);

            var client = new RestClient(CommonConnection.Authority + "dbconnections/change_password");
            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("content-type", "application/json");
            request.AddParameter("application/json", output, ParameterType.RequestBody);
            RestResponse response = client.Execute(request);
            if (response.IsSuccessful)
            {
                _logger.Information($"ResetPWD Email Sent");
            }
            else
            {
                _logger.Information($"ResetPWD Email Failed");
            }
        }

        private void RoleStatusMethod(RoleStatus model, Guid roleId)
        {
            if (model.TableName == "Security.Role")
            {
                var data = _customerContext.RolesEntities.Where(x => x.Id == roleId).FirstOrDefault();
                if (data != null && data.Role == "Customer")
                {
                    throw new DomainException(SecurityConstants.You_cannot_InActive_Customer_Role);
                }
            }
        }

        private void UpdateRoleInCustomer(RoleStatus model, Guid id, int statusnew)
        {
            if (model.TableName == "Member.Customer")
            {
                _customerContext.Database.ExecuteSqlRaw(@"UPDATE asp SET asp.LockoutEnabled = @lockoutEnabled, ModifiedDate = GetDate()
                                                                    FROM Member.Customer mm
                                                                    JOIN AspNetUsers asp ON mm.UserId = asp.Id
                                                                    WHERE mm.Id = @customerId",
                                                                    new SqlParameter("@lockoutEnabled", statusnew == 2 ? 0 : statusnew),
                                                                    new SqlParameter("@customerId", id)
                );
            }
            else if (model.TableName == "Security.Role")
            {
                _customerContext.Database.ExecuteSqlRaw(@"UPDATE asp SET asp.LockoutEnabled = @lockoutEnabled, ModifiedDate = GetDate()
                                                                      FROM Member.Customer mm
                                                                      JOIN AspNetUsers asp ON mm.UserId = asp.Id
                                                                      JOIN Security.UserRole cu ON cu.CustomerId = mm.Id
                                                                      WHERE cu.Id = @userRoleId",
                                                                      new SqlParameter("@lockoutEnabled", statusnew == 2 ? 0 : statusnew),
                                                                      new SqlParameter("@userRoleId", id)
                );
            }
        }

        private async Task FillVaultCreation(CustomerState customerStatusVm, CustomerEntity customer)
        {
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.RegistrationProcess).Select(c => c.ValueorJson).FirstOrDefault();
            var result = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
            if ((result != null && result.IsApprovalRequireWhileSignup == true) && customer != null && customer.State.ToLower() == "approved" && string.IsNullOrEmpty(customer.VaultAccountId) && customer.AccountType.ToLower() != CommonConstants.Employee.ToLower())
            {
                Verification verification = new Verification();
                verification.CustomerId = customer.Id;
                verification.IsRegister = true;
                SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);

                await sender.SendMessage(verification);
            }
        }

        private async Task CustomerNotification(Customer.Entities.StatusHistory saveStatusHistory, CustomerEntity customerEntity)
        {
            string customerSubStatus = customerEntity.State.ToLower() == "approved" ? "Approved" : saveStatusHistory.CustomerSubStatus;
            string customerSubStatutsNoticationType = customerSubStatus + " " + "NOTIFICATION";
            var (CustomerStatusTemplate, mailSubject) = EmailTemplate(customerSubStatutsNoticationType);
            await ActivationNotification(customerEntity, CustomerStatusTemplate, mailSubject, "Cards", "Notices");
        }

        private async Task ActivationNotification(CustomerEntity customerEntity, string Message, string Title, string appName, string NotificationType)
        {
            MobileNotification notification = new MobileNotification
            {
                CustomerId = customerEntity.Id,
                Message = Message,
                Title = Title,
                AppName = appName,
                NotificationType = NotificationType
            };

            _logger.Information(WalletLoggers.NotificationServiceBusExcutedSuccessfully, notification);
            SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("mobilenotifications:ServiceBusPublisher").Value, _configuration.GetSection("mobilenotifications:ServiceBusTopic").Value);
            await sender.SendMessage(notification);
        }



        private void SaveStatusHistory(string subType, string status, string fromstatus, Guid userId/*, Verification verification*/, string remarks)
        {
            Customer.Entities.StatusHistory saveStatusHistory = new Customer.Entities.StatusHistory();
            saveStatusHistory.ID = Guid.NewGuid();
            saveStatusHistory.TypeId = userId;
            saveStatusHistory.Type = CommonConstants.OnBoard;
            saveStatusHistory.Status = status;
            saveStatusHistory.CreatedDate = DateTime.UtcNow;
            saveStatusHistory.PayLoad = subType;
            saveStatusHistory.FromStatus = fromstatus;
            saveStatusHistory.Remarks = remarks;
            saveStatusHistory.SubType = subType;
            _customerContext.Add(saveStatusHistory);
            _customerContext.SaveChanges();
        }

        private Customer.Entities.StatusHistory SaveCustomerStatusHistory(CustomerEntity customerEntity, CustomerState customerStatusVm, string customerOldStatus)
        {
            Customer.Entities.StatusHistory saveStatusHistory = new Customer.Entities.StatusHistory();
            saveStatusHistory.ID = Guid.NewGuid();
            saveStatusHistory.TypeId = customerEntity.Id;
            saveStatusHistory.Type = "Customer";
            saveStatusHistory.Status = customerOldStatus;
            saveStatusHistory.CreatedDate = DateTime.UtcNow;
            saveStatusHistory.PayLoad = JsonConvert.SerializeObject(customerStatusVm);
            saveStatusHistory.FromStatus = customerStatusVm.State;
            saveStatusHistory.CreatedBy = customerStatusVm.Modifiedby;
            saveStatusHistory.Remarks = customerStatusVm.Remarks;
            saveStatusHistory.SubType = "Customer";
            saveStatusHistory.CustomerSubStatus = customerStatusVm.CustomerSubStatus;
            _customerContext.statusHistories.Add(saveStatusHistory);
            return saveStatusHistory;
        }
        private Customer.Entities.StatusHistory SaveCustomersStatusHistory(CustomerEntity customerEntity, Customers customerStatusVm, string customerOldStatus)
        {
            Customer.Entities.StatusHistory saveStatusHistory = new Customer.Entities.StatusHistory();
            saveStatusHistory.ID = Guid.NewGuid();
            saveStatusHistory.TypeId = customerEntity.Id;
            saveStatusHistory.Type = "Customer";
            saveStatusHistory.Status = customerOldStatus;
            saveStatusHistory.CreatedDate = DateTime.UtcNow;
            saveStatusHistory.PayLoad = JsonConvert.SerializeObject(customerStatusVm);
            saveStatusHistory.FromStatus = customerStatusVm.State;
            saveStatusHistory.CreatedBy = customerEntity.ModifiedBy;
            saveStatusHistory.Remarks = customerEntity.Remarks;
            saveStatusHistory.SubType = "Customer";
            //  saveStatusHistory.CustomerSubStatus = customerEntity.cus;
            _customerContext.statusHistories.Add(saveStatusHistory);
            return saveStatusHistory;
        }

        private static void updateisPhoneVerified(bool? isPhoneverified, Guid userId/*, string modifiedBy*/)
        {
            string con = CommonConnection.DBConnection;
            using (SqlConnection connection = new(con))
            {
                connection.Open();

                string query = "update dbo.AspNetUsers set PhoneNumberConfirmed='" + isPhoneverified + "' where Id='" + userId + "';update Member.Customer set ModifiedDate=getdate()  where UserId='" + userId + "'";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        private static void updateisEmailVerification(Guid? customerId, bool? isEmailVerification, Guid? userId/*, string modifiedBy*/)
        {
            string con = CommonConnection.DBConnection;
            using (SqlConnection connection = new(con))
            {
                connection.Open();
                string query = "update Member.Customer set IsEmailVerified='" + isEmailVerification + "', ModifiedDate=getdate() where  Id='" + customerId + "';update dbo.AspNetUsers set EmailConfirmed='" + isEmailVerification + "' where Id='" + userId + "'";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        private string GetStreamid()
        {

            string id = _configuration.GetSection("Web3Exchange").Value;
            return id ?? string.Empty;

        }

        private static AuditlogModel FillAuditlogModel(Guid? customerId, Guid typeId, string feature, string action, string table, string description, bool isAdmin)
        {
            AuditlogModel auditlogModel = new AuditlogModel
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Product = feature,
                Action = action,
                Table = table,
                TypeId = typeId,
                Date = DateTime.UtcNow,
                Description = description,
                ActionState = "Completed",
                ActionType = isAdmin ? "Admin Action" : "User Action",
            };


            return auditlogModel;
        }

        private decimal GetCurrencyInCrypto(string coin, string currency, decimal currencyAmount)
        {
            string? rate = null;

            PollySharpService _pollySharpService = new PollySharpService(_logger);
            rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetFiatToCryptoTickerValue?price=" + currencyAmount + "&from=" + currency + "&to=" + coin + "").Result;
            if (!string.IsNullOrEmpty(rate) && decimal.TryParse(rate, out var decimalRate))
            {
                return decimalRate;
            }
            else
            {
                return 0;
            }
        }

        private List<CoinGecokCache> CoinGecko(out List<CoinGecokCache> coins)
        {
            coins = _getCoinGeckoCache.CoinGeckoCache(_cache, CoinGeckokey);
            return coins;
        }

        private static decimal CoinAPICryptoInCurrency(List<CoinGecokCache> coins, string walletCode, decimal cryptovalue)
        {
            decimal coinvalue = coins.Where(x => x.symbol == walletCode).Select(v => v.current_price).FirstOrDefault();
            var amount = Convert.ToDecimal(coinvalue) * cryptovalue;
            return Convert.ToDecimal(coinvalue) * cryptovalue;
        }

        private async Task UpdateAspnetuserClaims(CustomerEntity customerEntity)
        {
            var aspnetuserClaims = _customerContext.AspNetUserClaimsEntities.Where(a => a.UserId == customerEntity.UserId.ToString() && a.ClaimType == "idr").FirstOrDefault();
            if (aspnetuserClaims != null)
            {
                string rolename = AesEncryptDecrypt.EncryptClaims(customerEntity.Role);
                aspnetuserClaims.ClaimValue = rolename;
                _customerContext.AspNetUserClaimsEntities.Update(aspnetuserClaims);
                await _customerContext.SaveChangesAsync();
            }
        }

        private static void CustomerValidation(CustomerCredits customerCredits)
        {
            if (customerCredits.CustomerId.Count == 0 || customerCredits.CustomerId == null)
            {
                throw new DomainException("Please select record");
            }
        }

        private static void FillModel2Entity(ReferralUpdate referral, CustomerEntity customerData)
        {
            referral.ReferralCode = customerData.ReferralCode;
            referral.IsCustomerUpdated = customerData.CustomerSteps;
        }
        private static void FillModel2Entity(Customers customer, bool isReferralRequired, bool isReferralMandatory, CustomerEntity customerEntity)
        {
            // Flags
            customer.IsReferralRequired = isReferralRequired;
            customer.IsReferralMandatory = isReferralMandatory;

            // Identity
            customer.Id = customerEntity.Id;
            customer.UserId = customerEntity.UserId;
            customer.UserName = customerEntity.UserName;
            customer.Email = customerEntity.Email;
            customer.Role = customerEntity.Role;
            customer.Status = (int)customerEntity.Status;
            customer.UserCreated = customerEntity.UserCreated;

            // Name and contact
            customer.FirstName = customerEntity.FirstName;
            customer.LastName = customerEntity.LastName;
            customer.FullName = customerEntity.FullName;
            customer.PhoneNo = customerEntity.PhoneNo;
            customer.Phonecode = customerEntity.PhoneCode;

            // Address and country
            customer.Country = customerEntity.Country;
            customer.State = customerEntity.State;
            customer.CustomerState = customerEntity.State;

            // Business info
            customer.BusinessName = customerEntity.BusinessName;
            customer.Position = customerEntity.Position;

            // Verification and profile
            customer.IsEmialVerified = customerEntity.IsEmailVerified;
            customer.ProfilePic = customerEntity.ProfilePic;
            customer.DOB = customerEntity.DOB;

            // Referral
            customer.ReferralCode = customerEntity.ReferralCode;

            // Other
            customer.Reference = customerEntity.Reference;
            customer.Currency = customerEntity.Currency;
            customer.CreatedDate = customerEntity.CreatedDate;
            customer.IsCustomerUpdated = customerEntity.CustomerSteps;
        }

        private void CustomerAuditLogs(CustomerCredits customerCredits, CustomerEntity customer, int count)
        {
            TimeZoneInfo switzerlandTimeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
            Customer.Entities.StatusHistory statusHistory = new Customer.Entities.StatusHistory()
            {
                ID = Guid.NewGuid(),
                TypeId = customer.Id,
                Type = "Customer Credit",
                SubType = null,
                Status = "Updated",
                CreatedDate = DateTime.UtcNow,
                Remarks = count == 1 ? (customerCredits.isTopUp ? (customerCredits.ModifiedBy + " has " + "Top up/Deduct " + customerCredits.CreditValue.ToString("N0") + " on " + TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, switzerlandTimeZone).ToString()) : (customerCredits.ModifiedBy + " has " + "Overwrite " + customerCredits.CreditValue.ToString("N0") + " on " + TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, switzerlandTimeZone).ToString()))
                :
                (customerCredits.isTopUp ? (customerCredits.ModifiedBy + " has " + "Batch Top up/Deduct " + customerCredits.CreditValue.ToString("N0") + " on " + TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, switzerlandTimeZone).ToString()) : (customerCredits.ModifiedBy + " has " + "Batch Overwrite " + customerCredits.CreditValue.ToString("N0") + " on " + TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, switzerlandTimeZone).ToString())),
                CreatedBy = customerCredits.ModifiedBy,
                FromStatus = null,
                PayLoad = JsonConvert.SerializeObject(customerCredits),
            };
            _customerContext.Entry(statusHistory).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.statusHistories.Add(statusHistory);
        }

        private static void PhonenoandEmailApproval(Signup signupVM, bool isEmailApprovalRequired, bool isPhNoApprovalRequired, AspNetUsersEntity userData, CustomerEntity customerEntity)
        {
            // Handle phone number confirmation
            userData.PhoneNumberConfirmed = !isPhNoApprovalRequired;

            // Handle email confirmation only if not already verified
            if (customerEntity.IsEmailVerified != true && !isEmailApprovalRequired)
            {
                userData.EmailConfirmed = true;
            }
        }

        private CustomerEntity MemberModel2Entity(CustomerEntity customerEntity, Signup signUp, bool isReferralRequired, string accountType, string firstName, string lastName, string gender, DateTime? DOB, DateTime? incorporationDate, string businessName)
        {
            if (DOB.HasValue && DOB.Value > DateTime.Now.AddYears(-18))
                throw new DomainException("Customer must be at least 18 years old.");


            if (incorporationDate.HasValue && incorporationDate.Value > DateTime.Now)
                throw new DomainException("Incorporation date must be a present or past date.");

            customerEntity ??= new CustomerEntity(); // <- this prevents null reference


            customerEntity.FirstName = firstName != null ? firstName.Trim() : firstName;
            customerEntity.LastName = lastName != null ? lastName.Trim() : lastName;

            customerEntity.AccountName = signUp.AccountName;

            var referenceQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.ActionBehaviors).Select(c => c.ValueorJson).FirstOrDefault();
            var referenceresponse = JsonConvert.DeserializeObject<ReferenceConfiguration>(referenceQuery);
            //if (CommonConnection.ApplicationName.ToLower() == CommonConstants.Mlm.ToLower() || CommonConnection.ApplicationName.ToLower() == CommonConstants.Blaze.ToLower())
            if (referenceresponse?.ReferenceBehaviors?.ReferenceCodeGeneration == "Manual")
            {
                //customerEntity.Reference = customerEntity.BusinessName + (customerEntity.FirstName + " " + customerEntity.LastName);
                customerEntity.Reference = customerEntity.AccountName;
            }
            else
            {
                customerEntity.Reference = GenerateRandomString();
            }

            customerEntity.DOB = DOB;
            customerEntity.AccountType = accountType;
            customerEntity.Status = RecordStatus.Active;
            customerEntity.CreatedDate = DateTime.Now;
            customerEntity.Country = signUp.Country != null ? signUp.Country : null;
            customerEntity.BusinessName = businessName != null ? businessName.Trim() : businessName;

            //customerEntity.UserCreated = accountType.ToLower() == CommonConstants.Business.ToLower() ? businessAccount.BusinessName : personalAccount.FirstName + " " + personalAccount.LastName;

            customerEntity.UserCreated = accountType.Equals(CommonConstants.Business, StringComparison.OrdinalIgnoreCase)
        ? businessName ?? string.Empty
        : $"{firstName} {lastName}".Trim();

            customerEntity.PhoneCode = signUp.PhoneCode;
            customerEntity.PhoneNo = signUp.PhoneNo;

            customerEntity.FullName = customerEntity.BusinessName + (customerEntity.FirstName + " " + customerEntity.LastName);
            customerEntity.ReferralCode = customerEntity.ReferralCode;

            customerEntity.Currency = CommonConstants.USD;
            customerEntity.Gender = gender;
            customerEntity.IsCustomCommission = false;

            customerEntity.IncorporationDate = incorporationDate;

            customerEntity.ParentId = customerEntity.Id;
            string name = string.Empty;
            if (signUp.PlacementAccId != null)
            {
                signUp.PlacementAccId = ReferralCustomerDetails(signUp.PlacementAccId, signUp.Position);
            }
            var teamInvite = _customerContext.TeamInvitesEntities.Where(a => a.Email == customerEntity.Email).FirstOrDefault();
            if (teamInvite != null)
            {
                customerEntity.Role = "Employee";
                customerEntity.ReferralCustomerId = teamInvite.CustomerId;
            }
            else
            {
                customerEntity.Role = accountType;
            }
            customerEntity.Position = signUp.Position;
            customerEntity.PlacementAccId = signUp.PlacementAccId;
            customerEntity.DOB = DOB;
            customerEntity.AccountName = signUp.AccountName;
            customerEntity.ModifiedDate = DateTime.Now;
            return customerEntity;
        }




        private Guid? ReferralCustomerDetails(Guid? customerId, string position)
        {
            var existingUser = _customerContext.CustomerEntities.Where(x => x.ReferralCustomerId == customerId && x.Position != null && x.Position.ToLower() == position.ToLower()).FirstOrDefault();
            if (existingUser != null)
            {
                return ReferralCustomerDetails(existingUser.Id, position);
            }

            return customerId;
        }

        private async Task UpdateCustomerMembershipType(Guid customerId)
        {
            var customerEntity = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();

            if (customerEntity != null)
            {
                if (customerEntity.AccountType == "Employee")
                {
                    customerEntity.IsSubscribed = false;
                }
                else if (!string.IsNullOrEmpty(customerEntity.AffiliateReferralCode))
                {
                    var commissionsMaster = await _customerContext.CommissionsMasterEntities
                        .FirstOrDefaultAsync(x => x.AffiliateReferralCode == customerEntity.AffiliateReferralCode && x.IsDefault == true && x.Type == customerEntity.AccountType);
                    customerEntity.MemberShipType = commissionsMaster?.Name;
                    //customerEntity.ReferralPercentage = commissionsMaster?.ReferralBonus;
                    customerEntity.CommissionMasterId = commissionsMaster?.Id;
                }
                else
                {
                    var commissionsMaster = await _customerContext.CommissionsMasterEntities.FirstOrDefaultAsync(x => x.Type == customerEntity.AccountType
                                             && x.IsDefault == true && x.AffiliateReferralCode == null);
                    customerEntity.MemberShipType = commissionsMaster?.Name;
                    //customerEntity.ReferralPercentage = commissionsMaster?.ReferralBonus;
                    customerEntity.CommissionMasterId = commissionsMaster?.Id;
                }
                customerEntity.IsSubscribed = customerEntity.MemberShipType != null ? true : false;
                _customerContext.CustomerEntities.Update(customerEntity);
                await _customerContext.SaveChangesAsync();
            }
        }

        private static void EmailandKycVerify(Signup signupVM, bool isKycRequired, bool isEmailApprovalRequired, CustomerEntity customerEntity, bool isReferralRequired)
        {
            if (customerEntity.IsEmailVerified != true && !isEmailApprovalRequired)
            {
                customerEntity.IsEmailVerified = true;
            }
        }



        private async Task AddingClientLogo(CustomerProfile customerdata, CustomerEntity customer)
        {
            var logos = GetConfiguration("ArthaPayConfiguration");
            if (customerdata != null)
            {
                if (!string.IsNullOrEmpty(logos))
                {
                    customerdata.DarkThemeLogo = JsonConvert.DeserializeObject<List<ArthaPayLogos>>(logos).ToList().Where(x => x.Name.ToLower() == CommonConstants.DarkThemeLogo.ToLower()).Select(x => x.Url).FirstOrDefault();
                    customerdata.LightThemeLogo = JsonConvert.DeserializeObject<List<ArthaPayLogos>>(logos).ToList().Where(x => x.Name.ToLower() == CommonConstants.LightThemeLogo.ToLower()).Select(x => x.Url).FirstOrDefault();
                }
            }

            if (customer.Role == CommonConstants.Employee)
            {
                var reflogo = await _customerContext.CustomerEntities
                    .Where(x => x.Id == customerdata.ReferralCustomerId)
                    .Select(x => x.ReferralLogo ?? string.Empty)
                    .FirstOrDefaultAsync();

                var logoList = JsonConvert.DeserializeObject<List<ArthaPayLogos>>(logos);
                string defaultDarkUrl = logoList?.FirstOrDefault(x => string.Equals(x.Name, CommonConstants.DarkThemeLogo, StringComparison.OrdinalIgnoreCase))?.Url;
                string defaultLightUrl = logoList?.FirstOrDefault(x => string.Equals(x.Name, CommonConstants.LightThemeLogo, StringComparison.OrdinalIgnoreCase))?.Url;
                customerdata.DarkThemeLogo = !string.IsNullOrWhiteSpace(reflogo) ? reflogo : defaultDarkUrl;
                customerdata.LightThemeLogo = !string.IsNullOrWhiteSpace(reflogo) ? reflogo : defaultLightUrl;
            }

        }

        private async Task SetupApprovals(CustomerProfile customerdata, bool isPhoneVerified, bool isEmailVerified, bool isSubscribed, Guid customerId)
        {
            if (customerdata == null) return;
            customerdata.Metadata ??= new Dictionary<string, object>();

            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);

            customerdata.Metadata[CustomerConstants.IsReferralRequiredOrNot] =
                res?.IsReferralRequiredOrNot ?? CustomerConstants.Default_IsReferralRequiredOrNot;
            customerdata.Metadata[CustomerConstants.IsReferralMandatory] =
                res?.IsReferralMandatory ?? CustomerConstants.Default_IsReferralMandatory;
            customerdata.Metadata[CustomerConstants.IsInitialKycRequired] =
                res?.IsInitialKycRequired ?? CustomerConstants.Default_IsInitialKycRequired;
            customerdata.Metadata[CustomerConstants.IsAddressRequiredWhileSignup] =
                res?.IsAddressRequiredWhileSignup ?? CustomerConstants.Default_IsAddressRequiredWhileSignup;
            customerdata.Metadata[CustomerConstants.IsApprovalRequireWhileSignup] =
                res?.IsApprovalRequireWhileSignup ?? CustomerConstants.Default_IsApprovalRequireWhileSignup;
            customerdata.Metadata[CustomerConstants.IsPhoneNumberVerified] = isPhoneVerified;
            customerdata.Metadata[CustomerConstants.IsEmailVerified] = isEmailVerified;
            customerdata.Metadata[CustomerConstants.IsSubscribed] = isSubscribed;
            customerdata.Metadata[CustomerConstants.DisplayNetworkPosition] = res.DisplayNetworkPosition;
            customerdata.Metadata[CustomerConstants.IsNetworkPositionRequired] = res.IsNetworkPositionRequired;
            customerdata.Metadata[CustomerConstants.IsKycRequired] = res.IsKycRequired;
            customerdata.Metadata[CustomerConstants.KYCType] = res.kycType;
            customerdata.Metadata[CustomerConstants.ChooseAccount] = res?.ChooseAccount;
            customerdata.Metadata[CustomerConstants.IsSumsubShowOnPending] = res.IsSumsubShowOnPending;
            customerdata.Metadata[CustomerConstants.IsInitialVaultRequired] = res.IsInitialVaultRequired;
            customerdata.Metadata[CustomerConstants.IsPaymentRequired] = res.IsPaymentRequired;
            customerdata.Metadata[CustomerConstants.IsInitialPaymentRequired] = res.IsInitialPaymentRequired;
            customerdata.Metadata[CustomerConstants.IsExternalDocmentRequired] = res.IsExternalDocmentRequired;
            customerdata.Metadata[CustomerConstants.IsInitialExternalDocmentRequired] = res.IsInitialExternalDocmentRequired;
            customerdata.Metadata[CustomerConstants.IsShowReferral] = res.IsShowReferral;

            var decryptedRole = string.IsNullOrEmpty(customerdata.Role) ? null : AesEncryptDecrypt.DecryptString(customerdata.Role);

            var configurationData = EnvConfiguration.GetValueFromConfiguration(CommonConnection.DBConnection).FirstOrDefault();
            if (configurationData?.ValueorJson != null)
            {
                Configuration? configurationVm = JsonConvert.DeserializeObject<Configuration>(configurationData.ValueorJson);
                customerdata.Metadata[CustomerConstants.AdminEmail] = configurationVm?.SupportEmail;
            }

            customerdata.Metadata[CustomerConstants.IsDocsRequested] = _customerContext.caseEntity
                .Where(x => x.CustomerId == customerId && x.AppName == "All" && x.State != "Approved")
                .Any();
            customerdata.KYCType = res.kycType;
            if (!string.IsNullOrEmpty(decryptedRole) && decryptedRole.ToLower() == "employee")
            {
                customerdata.Metadata[CustomerConstants.IsKycRequired] = false;
                customerdata.Metadata[CustomerConstants.IsInitialKycRequired] = false;
                customerdata.KYCType = "Manual";
            }
        }
        private async Task FillSecurityCasesAndNotifications(Guid customerId, CustomerProfile customerdata)
        {
            var customerSecurityEntities = await _customerContext.customerSecurityEntities
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();

            var twoFactorVerified = customerSecurityEntities
                .Where(a => a.SecurityType == CommonConstants.GoogleAuthEnabled)
                .Select(a => a.IsEnable)
                .FirstOrDefault() ?? false;

            var isDocsRequested = _customerContext.caseEntity
                .Any(x => x.CustomerId == customerdata.Id && x.State != "Approved");

            customerdata.Metadata ??= new Dictionary<string, object>();

            customerdata.Metadata[CustomerConstants.TwofactorVerified] = twoFactorVerified;
            customerdata.Metadata[CustomerConstants.IsDocsRequested] = isDocsRequested;
        }

        private async Task CheckandFillEmployee(CustomerProfile customerdata)
        {
            if (customerdata.AccountType == null)
            {
                var teamInvites = await _customerContext.TeamInvitesEntities.Where(x => x.Email.ToLower() == customerdata.Email.ToLower()).FirstOrDefaultAsync();
                if (teamInvites != null)
                {
                    var referManager = await _customerContext.CustomerEntities.Where(x => x.Id == teamInvites.CustomerId).FirstOrDefaultAsync();

                    if (referManager != null)
                    {
                        customerdata.Name = teamInvites.FirstName;
                        customerdata.Email = teamInvites.Email;
                    }
                }
            }
        }

        #endregion PrivateMethods



        #region Mlm and Blaze
        public async Task<IQueryable<MembershipsGridVM>> GetMembership(Guid customerId)
        {
            try
            {
                _logger.Information(WalletConstant.GetMembership_Execution_Started);
                var parentAccountIds = _customerContext.CustomerEntities.Where(c => c.ParentId == customerId).Select(c => c.Id);

                var accountsData = (from customer in _customerContext.CustomerEntities
                                    where customer.ParentId == customerId || (customer.ParentId != null && parentAccountIds.Contains(customer.ParentId.Value))
                                    select new MembershipsGridVM
                                    {
                                        Id = customer.Id,
                                        Name = customer.FullName,
                                        CreatedDate = customer.CreatedDate,
                                        MembershipType = customer.MemberShipType,
                                        State = customer.State,
                                        Reference = customer.Reference,
                                        PVPoints = customer.PVPoints,
                                        Amount = customer.Amount,
                                        MembershipId = customer.CommissionMasterId
                                    }).OrderBy(a => a.CreatedDate).AsQueryable();
                _logger.Information(WalletConstant.GetMembership_Execution_Started);

                return await Task.FromResult(accountsData);
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, CustomerId = customerId };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public async Task<string> SaveMembership(SaveMembershipsVM saveMembershipVM, bool isRegister, string? type = null)
        {
            try
            {
                _logger.Information(LoggerMessages.CreateMembership);

                DecryptSaveMemberShip(saveMembershipVM);

                var referralCustomer = await _customerContext.CustomerEntities.Where(a => a.Id == saveMembershipVM.AccountId).FirstOrDefaultAsync();

                var applicationName = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == "Application Name").Select(c => c.ValueorJson).FirstOrDefault();

                await ValidationsForSaveMembership(saveMembershipVM, isRegister, referralCustomer, applicationName);

                await UpdatePlacementId(saveMembershipVM);

                var role = await _customerContext.RolesEntities.Where(a => a.Role.ToLower() == CustomerConstants.Personal.ToLower() && a.Status == 1).FirstOrDefaultAsync();

                Guid customerId = Guid.NewGuid();
                Guid userId = InsertAspNetusers(saveMembershipVM, isRegister, customerId);

                _logger.Information(LoggerMessages.CustomerEntity);
                CustomerEntity customerEntity = new CustomerEntity();
                customerEntity = FillCustomerEntityData(saveMembershipVM, referralCustomer, role, customerEntity, isRegister, userId, customerId);
                _logger.Information(LoggerMessages.CustomerEntity);

                _auditLogInsertion.InsertAuditLog(customerId, CustomerConstants.Mlm, CustomerConstants.CustomerSecurity, CustomerConstants.Submitted, "", "", "", CustomerConstants.CustomerSecurity, Guid.Empty);
                List<CustomerSecurityEntity> customerSecurities = InsertCustomerSecurity(customerId);
                _customerContext.customerSecurityEntities.AddRange(customerSecurities);
                _auditLogInsertion.InsertAuditLog(customerEntity.Id, CustomerConstants.Mlm, CustomerConstants.CustomerSecurity, CustomerConstants.Completed, "", "", JsonConvert.SerializeObject(customerSecurities), CustomerConstants.CustomerSecurity, Guid.Empty);

                if (saveMembershipVM.SaveProductModel != null)
                    saveMembershipVM.SaveProductModel.Id = customerEntity.Id;

                await _customerContext.SaveChangesAsync();

                SendingMailToCustomer(customerEntity, _configuration.GetSection("Password").Value);

                _auditLogInsertion.InsertAuditLog(customerEntity.Id, CustomerConstants.Mlm, CustomerConstants.VaultAccountCreation, CustomerConstants.Submitted, "", "", "", CustomerConstants.VaultAccountCreation, Guid.Empty);

                await FillVaultCreation(customerEntity.Id, saveMembershipVM.SaveProductModel, isRegister);

                _logger.Information(LoggerMessages.CreateMembershipCompleted);



                return "Saved successfully";

            }
            catch (DomainException ex)
            {
                _auditLogInsertion.InsertAuditLog(saveMembershipVM.Id, CustomerConstants.Mlm, CustomerConstants.SaveMembership, CustomerConstants.Error, "", "", JsonConvert.SerializeObject(ex.Message), CustomerConstants.SaveMembership, Guid.Empty);
                var additionalProperties = new { ErrorCode = ErrorCode.CreateMembership };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.CreateMembership };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }


        private async Task<RestResponse> FillRestAPIExecution(string req, string url, Method method)
        {
            var client = new RestClient(new RestClientOptions(new Uri(new Uri(CommonConnection.CardBaseUrl), url)));
            var request = new RestRequest();
            request.Method = method;

            var incomingHeaders = _httpContextAccessor.HttpContext?.Request?.Headers;

            if (incomingHeaders != null)
            {
                if (incomingHeaders.TryGetValue("Authorization", out var authHeaderValue))
                {
                    request.AddHeader("Authorization", authHeaderValue.ToString());
                }

                if (incomingHeaders.TryGetValue("customertoken", out var customerToken))
                {
                    request.AddHeader("customertoken", customerToken.ToString());
                }

                if (incomingHeaders.TryGetValue("nonce", out var nonce))
                {
                    request.AddHeader("nonce", nonce.ToString());
                }

                if (incomingHeaders.TryGetValue("signature", out var signature))
                {
                    request.AddHeader("signature", signature.ToString());
                }

                if (incomingHeaders.TryGetValue("timestamp", out var timestamp))
                {
                    request.AddHeader("timestamp", timestamp.ToString());
                }
            }

            _logger.Debug("Forwarded Bearer Token: " + incomingHeaders?["Authorization"].ToString());

            if (!string.IsNullOrEmpty(req))
            {
                request.AddHeader("Content-Type", "application/json");
                request.AddStringBody(req, DataFormat.Json);
            }

            var response = await client.ExecuteAsync(request);
            return response;
        }


        private static void DecryptSaveMemberShip(SaveMembershipsVM saveMembershipVM)
        {
            saveMembershipVM.Email = !string.IsNullOrEmpty(saveMembershipVM.Email) ? AesEncryptDecrypt.DecryptString(saveMembershipVM.Email) : null;
            saveMembershipVM.Name = !string.IsNullOrEmpty(saveMembershipVM.Name) ? AesEncryptDecrypt.DecryptString(saveMembershipVM.Name) : null;
            saveMembershipVM.PhoneNumber = !string.IsNullOrEmpty(saveMembershipVM.PhoneNumber) ? AesEncryptDecrypt.DecryptString(saveMembershipVM.PhoneNumber) : null;
            saveMembershipVM.PhoneCode = !string.IsNullOrEmpty(saveMembershipVM.PhoneCode) ? AesEncryptDecrypt.DecryptString(saveMembershipVM.PhoneCode) : null;
            saveMembershipVM.UserName = !string.IsNullOrEmpty(saveMembershipVM.UserName) ? AesEncryptDecrypt.DecryptString(saveMembershipVM.UserName) : null;
        }

        private Guid InsertAspNetusers(SaveMembershipsVM saveMembershipVM, bool isRegister, Guid customerId)
        {
            try
            {
                Guid userId = Guid.Empty;
                if (isRegister)
                {
                    AspNetUsersEntity aspNetUsers = new AspNetUsersEntity();
                    aspNetUsers = FillAspnetUsersData(saveMembershipVM, aspNetUsers);
                    _auditLogInsertion.InsertAuditLog(Guid.Parse(aspNetUsers.Id), CustomerConstants.Mlm, CustomerConstants.CustomerCreation, CustomerConstants.Completed, "", "", JsonConvert.SerializeObject(aspNetUsers), CustomerConstants.CustomerCreation, Guid.Empty);
                    _customerContext.AspNetUsersEntities.Add(aspNetUsers);
                    UserRoleVm model = new()
                    {
                        Id = customerId,
                        UserId = aspNetUsers.Id,
                        Email = aspNetUsers.Email,
                    };

                    List<AspNetUserClaimsEntity> claims = InsertASPnetUserClaims(model);
                    aspNetUsers.AspNetUserClaims = claims;
                    _auditLogInsertion.InsertAuditLog(Guid.Parse(aspNetUsers.Id), CustomerConstants.Mlm, CustomerConstants.CustomerCreation, CustomerConstants.Completed, "", "", JsonConvert.SerializeObject(claims), CustomerConstants.CustomerCreation, Guid.Empty);
                    userId = Guid.Parse(aspNetUsers.Id);
                }
                return userId;
            }
            catch (Exception ex)
            {
                _auditLogInsertion.InsertAuditLog(customerId, CustomerConstants.Mlm, CustomerConstants.CustomerCreation, CustomerConstants.Completed, "", "", JsonConvert.SerializeObject(ex.Message), CustomerConstants.CustomerCreation, Guid.Empty);
                throw new DomainException(ex.Message);
            }

        }

        private async Task UpdatePlacementId(SaveMembershipsVM saveMembershipVM)
        {
            if (saveMembershipVM.PlacementAccId != null)
            {
                saveMembershipVM.PlacementAccId = await ReferralDetails(saveMembershipVM.PlacementAccId, saveMembershipVM.Position);
            }
        }

        private async Task ValidationsForSaveMembership(SaveMembershipsVM saveMembershipVM, bool isRegister, CustomerEntity referralCustomer, string applicationName)
        {
            var name = saveMembershipVM.Name?.Trim().ToLower();
            var email = saveMembershipVM.Email?.Trim().ToLower();
            var username = saveMembershipVM.UserName?.Trim().ToLower();
            var isEdit = saveMembershipVM.Id != Guid.Empty;
            if (referralCustomer == null)
            {
                throw new DomainException(LoggerMessages.InvalidaReferrlCode);
            }

            if (!string.IsNullOrEmpty(saveMembershipVM.Position) &&
            !saveMembershipVM.Position.Trim().ToLower().Equals("left") &&
            !saveMembershipVM.Position.Trim().ToLower().Equals("right"))
            {
                throw new DomainException("Position must be 'Left' or 'Right'.");
            }

            var potentialConflicts = await _customerContext.CustomerEntities
                .Where(x =>
                    (name != null && x.AccountName.ToLower() == name) ||
                    (email != null && x.Email.ToLower() == email) ||
                    (username != null && x.UserName.ToLower() == username))
                .Select(x => new { x.Id, x.AccountName, x.Email, x.UserName })
                .ToListAsync();

            foreach (var customer in potentialConflicts)
            {
                if (!isEdit || customer.Id != saveMembershipVM.Id)
                {
                    if (customer.AccountName?.ToLower() == name)
                        throw new DomainException(LoggerMessages.AccountNameAlredyExists);

                    if (email != null && customer.Email?.ToLower() == email)
                        throw new DomainException(LoggerMessages.EmailNameAlredyExists);

                    if (username != null && customer.UserName?.ToLower() == username)
                        throw new DomainException(LoggerMessages.UserNameAlredyExists);
                }
            }

            if (applicationName.ToLower() == CustomerConstants.MLM.ToLower())
            {

                if (saveMembershipVM.CountryOfResidence != null && saveMembershipVM.SaveProductModel == null && saveMembershipVM.IsShopper == false)
                {
                    var products = await _customerContext.MlmProductsEntities.Where(x => x.CountryRestrictions.Contains(saveMembershipVM.CountryOfResidence) && x.CommissionsMasterId != null && x.Status == RecordStatus.Active && x.IsPublished == true && x.AvailableStock > 0).FirstOrDefaultAsync();
                    if (products == null)
                        throw new DomainException(LoggerMessages.ProductNotThereWithCountry);
                }
                if (saveMembershipVM.SaveProductModel != null && saveMembershipVM.SaveProductModel.PackageId != Guid.Empty)
                {
                    if (saveMembershipVM.SaveProductModel.ShippingAddressId == null)
                    {
                        throw new DomainException(LoggerMessages.ShippingAddress);
                    }
                    var package = await _customerContext.CommissionsMasterEntities.FirstOrDefaultAsync(x => x.Id == saveMembershipVM.SaveProductModel.PackageId);
                    if (package == null)
                    {
                        throw new DomainException("Package doesn't exist.");
                    }

                    decimal? currentPrice = 0M;
                    if (saveMembershipVM.SaveProductModel.ShippingAddressId != null)
                    {
                        var product = await _customerContext.MlmProductsEntities.Where(x => saveMembershipVM.SaveProductModel.ProductIds.Keys.Contains(x.Id)).FirstOrDefaultAsync();
                        if (product.AvailableStock <= 0 || product.AvailableStock == null)
                        {
                            throw new DomainException(CommonConstants.OutOfStock);
                        }
                        if (saveMembershipVM.SaveProductModel.ProductIds.ContainsKey(product.Id))
                        {
                            int quantity = saveMembershipVM.SaveProductModel.ProductIds[product.Id];
                            currentPrice = product.CurrentPrice * quantity;

                        }
                    }
                    //else if (applicationName.ToLower() == CustomerConstants.Web3.ToLower())
                    //{
                    //    await CheckBinanceTransaction(saveMembershipVM.Txhash, product.CurrentPrice * quantity);
                    //}
                    else
                        currentPrice = package.Amount;

                    if (saveMembershipVM.SaveProductModel != null && saveMembershipVM.SaveProductModel.PaymentMethod.ToLower() == CustomerConstants.Wallets.ToLower() || saveMembershipVM.SaveProductModel.PaymentMethod.ToLower() == CustomerConstants.Ewallet.ToLower())
                    {
                        var customerWallet = await _customerContext.CustomerWallets.Where(x => x.Id == saveMembershipVM.SaveProductModel.WalletId).FirstOrDefaultAsync();
                        if (customerWallet != null)
                        {
                            if (customerWallet.Amount < currentPrice)
                            {
                                throw new DomainException(LoggerMessages.Youdonthavesufficientbalance);
                            }
                        }
                    }
                }
            }
        }
        private async Task CheckBinanceTransaction(string txHash, decimal? amount)
        {
            if (string.IsNullOrEmpty(txHash))
                throw new DomainException("Transaction hash is required.");
            var txExists = await _customerContext.web3CallBackLogsEntities.FirstOrDefaultAsync(x => x.TxHash == txHash);
            if (txExists != null)
            {
                if (txExists.Status.ToLower() == CustomerConstants.Completed.ToLower())
                {
                    if (txExists.Amount <= amount)
                    {
                        throw new DomainException(CustomerConstants.Youdonthavesufficientbalance);
                    }
                }
            }
            const string BscTestnetRpc = "https://data-seed-prebsc-1-s1.binance.org:8545/";
            var web3 = new Web3(BscTestnetRpc);

            var receipt = await web3.Eth.Transactions.GetTransactionReceipt.SendRequestAsync(txHash);

            if (receipt == null)
                throw new DomainException("Transaction is not yet confirmed");

            if (receipt.Status.Value != 1)
                throw new DomainException("Transaction failed on blockchain execution");

            var transaction = await web3.Eth.Transactions.GetTransactionByHash.SendRequestAsync(txHash)
                ?? throw new DomainException("Transaction not found on blockchain");

            decimal onChainAmount = Web3.Convert.FromWei(transaction.Value);

            if (onChainAmount < amount)
            {
                throw new DomainException(
                    $"Insufficient payment. Received: {onChainAmount} BNB, Required: {amount} BNB");
            }
        }
        private List<CustomerSecurityEntity> InsertCustomerSecurity(Guid customerId)
        {
            List<CustomerSecurityEntity> customerSecurities = new();
            CustomerSecurityEntity EmailcustomerSecurity = new CustomerSecurityEntity();
            EmailcustomerSecurity.Id = Guid.NewGuid();
            EmailcustomerSecurity.CustomerId = customerId;
            EmailcustomerSecurity.SecurityType = CommonConstants.EmailVerification;
            customerSecurities.Add(EmailcustomerSecurity);

            CustomerSecurityEntity PhonecustomerSecurity = new CustomerSecurityEntity();
            PhonecustomerSecurity.Id = Guid.NewGuid();
            PhonecustomerSecurity.CustomerId = customerId;
            PhonecustomerSecurity.SecurityType = CommonConstants.PhoneVerification;
            customerSecurities.Add(PhonecustomerSecurity);

            CustomerSecurityEntity TwoFatorcustomerSecurity = new CustomerSecurityEntity();
            TwoFatorcustomerSecurity.Id = Guid.NewGuid();
            TwoFatorcustomerSecurity.CustomerId = customerId;
            TwoFatorcustomerSecurity.SecurityType = CommonConstants.TwoFactorVerification;
            customerSecurities.Add(TwoFatorcustomerSecurity);
            return customerSecurities;
        }
        private void SendingMailToCustomer(CustomerEntity customerEntity, string passWord)
        {
            var applicationUrl = _configuration.GetSection("CallbackUrl").Value;
            var (emailtemplate, mailSubject) = EmailTemplate();
            string cardtemplate = null;
            cardtemplate = emailtemplate.Replace("{{Your Name}}", customerEntity.UserName).Replace("{{Your Password}}", passWord).Replace("{{Your Application URL}}", applicationUrl).Replace("{User's Name}", customerEntity.UserName).Replace("{{Tenant}}", _configuration.GetSection("Tenant").Value).Replace("{{Support Email}}", _configuration.GetSection("SupportEmail").Value);
            Email emailClass = new Email();
            emailClass.IsHtml = true;
            emailClass.ToAddress = customerEntity.Email;
            emailClass.Subject = mailSubject;
            emailClass.Body = cardtemplate;
            emailClient.SendMailgun(emailClass, "", customerEntity.Email, null);
        }

        private AspNetUsersEntity FillAspnetUsersData(SaveMembershipsVM saveMembershipVM, AspNetUsersEntity aspNetUsers)
        {
            aspNetUsers.Id = Guid.NewGuid().ToString();
            aspNetUsers.UserName = saveMembershipVM.UserName;
            aspNetUsers.NormalizedUserName = saveMembershipVM.UserName.ToUpper();
            aspNetUsers.Email = saveMembershipVM.Email;
            aspNetUsers.NormalizedEmail = saveMembershipVM.Email.ToUpper();
            aspNetUsers.PhoneNumber = saveMembershipVM.PhoneCode + saveMembershipVM.PhoneNumber;
            aspNetUsers.PasswordHash = _configuration.GetSection("PasswordHash").Value;
            aspNetUsers.TwoFactorEnabled = false;
            aspNetUsers.EmailConfirmed = true;
            aspNetUsers.PhoneNumberConfirmed = true;
            aspNetUsers.AccessFailedCount = 0;
            aspNetUsers.LockoutEnabled = true;
            aspNetUsers.SecurityStamp = aspNetUsers.Id.Replace("-", "");
            aspNetUsers.ConcurrencyStamp = Guid.NewGuid().ToString();
            return aspNetUsers;
        }

        private CustomerEntity FillCustomerEntityData(SaveMembershipsVM saveMembershipVM, CustomerEntity referralCustomer, RolesEntity role, CustomerEntity customerEntity, bool isRegister, Guid userId, Guid customerId)
        {
            customerEntity.Id = customerId;
            customerEntity.UserId = userId;
            customerEntity.UserName = saveMembershipVM.UserName ?? saveMembershipVM.Name;
            customerEntity.FirstName = saveMembershipVM.FirstName;
            customerEntity.LastName = saveMembershipVM.LastName;
            //customerEntity.FullName = saveMembershipVM.Name;
            customerEntity.FullName = saveMembershipVM.Email == null ? saveMembershipVM.Name : (saveMembershipVM.FirstName + " " + saveMembershipVM.LastName);
            customerEntity.DOB = saveMembershipVM.DOB;
            customerEntity.Country = saveMembershipVM.CountryOfResidence;
            customerEntity.PhoneCode = saveMembershipVM.PhoneCode;
            customerEntity.PhoneNo = saveMembershipVM.PhoneNumber;
            //customerEntity.ReferralCode = referralCustomer.FullName;
            customerEntity.ReferralCode = referralCustomer.Reference;
            customerEntity.ReferralCustomerId = referralCustomer.Id;
            customerEntity.ParentId = !isRegister ? saveMembershipVM.Id : customerEntity.Id;
            customerEntity.Position = saveMembershipVM.Position;
            customerEntity.Gender = saveMembershipVM.Gender;
            customerEntity.Reference = saveMembershipVM.Name;
            customerEntity.State = CustomerConstants.Pending;
            customerEntity.Status = RecordStatus.Active;
            customerEntity.CreatedDate = DateTime.UtcNow;
            customerEntity.PlacementAccId = saveMembershipVM.PlacementAccId;
            if (saveMembershipVM.IsShopper == true)
            {
                var packages = _customerContext.CommissionsMasterEntities.Where(x => x.IsDefault == true).FirstOrDefault();
                if (packages != null)
                {
                    customerEntity.CommissionMasterId = packages.Id;
                    customerEntity.MemberShipType = packages.Name;
                }

            }
            else
                customerEntity.CommissionMasterId = saveMembershipVM?.SaveProductModel?.PackageId;
            customerEntity.Email = saveMembershipVM.Email;
            customerEntity.IsEmailVerified = true;
            customerEntity.Role = role.Role;
            customerEntity.RoleId = role.Id;
            customerEntity.AccountType = CustomerConstants.Personal;
            customerEntity.AccountName = saveMembershipVM.Name;
            _customerContext.CustomerEntities.Add(customerEntity);
            return customerEntity;
        }


        private async Task FillVaultCreation(Guid Id, SaveProductModel saveProductModel, bool isRegister)
        {
            try
            {
                VerificationVm verification = new VerificationVm();
                verification.CustomerId = Id;
                verification.IsRegister = isRegister;
                verification.SaveProductModel = saveProductModel;
                SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                await sender.SendMessage(verification);
                var isAffiliateNetworkEnable = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.IsAffiliateNetworkEnable).Select(c => c.ValueorJson).FirstOrDefault();
                if (Convert.ToBoolean(isAffiliateNetworkEnable) == true)
                {
                    SBPublisher sender1 = new SBPublisher(_configuration, _logger, _configuration.GetSection("MemberNetworks:ServiceBusPublisher").Value, _configuration.GetSection("MemberNetworks:ServiceBusTopic").Value);
                    await sender1.SendMessage(Id);
                }
            }
            catch
            {
                _logger.Error("KycVerification Execuation Failed");
            }
        }
        private async Task FillVaultCreation(Signup signupVM, Customers customer, bool isApprovalRequireWhileSignup, bool isInitialVaultRequired, CustomerEntity customerEntity, bool? IsphonenumberRequire)
        {

            Verification verification = new Verification();
            verification.CustomerId = customerEntity.Id;
            verification.IsRegister = true;
            if (!isApprovalRequireWhileSignup && isInitialVaultRequired && customer.State.ToLower() == CommonConstants.Approved.ToLower() && customerEntity.AccountType.ToLower() != CommonConstants.Employee.ToLower() && IsphonenumberRequire == false)
            {
                SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                await sender.SendMessage(verification);
            }

            #region Activity Insertion
            var now = DateTime.UtcNow;
            var payload = JsonConvert.SerializeObject(verification);
            //        var activities = new List<ActivityEntities>
            //{  new ActivityEntities { Id = Guid.NewGuid(),CustomerId=customerEntity.Id,Feature="Onboarding",Payload=payload, Action = "Vault Creation",RouteMethod="api/activity/registration",RetryCount = 0, Status = "Pending",Recorder=1, CreatedAt = now,Url= CommonConnection.ActivityURL},
            //    new ActivityEntities { Id = Guid.NewGuid(),CustomerId=customerEntity.Id,Feature="Onboarding",Payload=payload, Action = "Fiatwallets Creation",RouteMethod="api/activity/registration", RetryCount = 0, Status = "Pending",Recorder=2, CreatedAt = now,Url= CommonConnection.ActivityURL},
            //    new ActivityEntities { Id = Guid.NewGuid(),CustomerId=customerEntity.Id,Feature="Onboarding",Payload=payload, Action = "Cryptowallets Creation",RouteMethod="api/activity/registration", RetryCount = 0, Status = "Pending",Recorder=3, CreatedAt = now,Url= CommonConnection.ActivityURL},
            //    new ActivityEntities { Id = Guid.NewGuid(),CustomerId=customerEntity.Id,Feature="Onboarding",Payload=payload, Action = "MerchantVaultSave",RouteMethod="api/activity/registration", RetryCount = 0, Status = "Pending",Recorder=4, CreatedAt = now,Url=CommonConnection.ActivityURL},
            //    new ActivityEntities { Id = Guid.NewGuid(),CustomerId=customerEntity.Id,Feature="Onboarding",Payload=payload, Action = "NoticationSettings",RouteMethod="api/activity/registration", RetryCount = 0, Status = "Pending",Recorder=5, CreatedAt = now,Url= CommonConnection.ActivityURL},

            //            };
            //        _customerContext.activityEntities.AddRange(activities);

            #endregion Activity Insertion
        }
        //public string GenerateRandomString()
        //{
        //    int length = 10;
        //    StringBuilder str_build = new();
        //    Random random = new();
        //    char letter;
        //    for (int i = 0; i < length; i++)
        //    {
        //        double flt = random.NextDouble();
        //        int shift = Convert.ToInt32(Math.Floor(25 * flt));
        //        letter = Convert.ToChar(shift + 65);
        //        str_build.Append(letter);
        //    }
        //    return str_build.ToString();
        //}

        public async Task<List<MembershipLuModel>> MembershipLu(Guid customerId)
        {
            var accountsData = await _customerContext.CustomerEntities
                .Where(customer => customer.ParentId == customerId)
                .OrderBy(customer => customer.CreatedDate)
                .Select(customer => new MembershipLuModel
                {
                    Id = customer.Id,
                    Name = customer.AccountName,
                    State = customer.State,
                    CreatedDate = customer.CreatedDate
                })
                .ToListAsync();

            return accountsData;
        }


        private static (string?, string?) EmailTemplate()
        {
            string query = "select Subject,Templatecontent from common.Template where code='Account Registration'";

            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
            SqlCommand sqlCommand = new(query, sqlConnection);
            sqlConnection.Open();
            sqlCommand.CommandType = System.Data.CommandType.Text;
            SqlDataReader dr = sqlCommand.ExecuteReader();
            string? template = null;
            string? mailSubject = null;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    template = dr["Templatecontent"].ToString();
                    mailSubject = dr["Subject"].ToString();
                }
            }
            sqlConnection.Close();
            return (template, mailSubject);
        }
        private static (string, string) EmailTemplate(string CustomerStatus)
        {
            string query = "select Subject,Templatecontent from common.Template where code= '" + CustomerStatus + "'";

            SqlConnection sqlConnection = new SqlConnection(CommonConnection.DBConnection);
            SqlCommand sqlCommand = new(query, sqlConnection);
            sqlConnection.Open();
            sqlCommand.CommandType = System.Data.CommandType.Text;
            SqlDataReader dr = sqlCommand.ExecuteReader();
            string template = null;
            string mailSubject = null;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    template = dr["Templatecontent"].ToString();
                    mailSubject = dr["Subject"].ToString();
                }
            }
            sqlConnection.Close();
            return (template, mailSubject);
        }
        private async Task<Guid> ReferralDetails(Guid? customerId, string position)
        {
            var existingUser = await _customerContext.CustomerEntities.Where(x => x.ReferralCustomerId == customerId && x.Position.ToLower() == position.ToLower()).FirstOrDefaultAsync();
            if (existingUser != null)
            {
                customerId = existingUser.Id;
                await ReferralDetails(customerId, position);
            }
            else
            {
                var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
                customerId = customer.Id;
            }
            return customerId.Value;
        }

        public ReferralMemberDetails GetReferralMemberDetails(string referalCode, string email)
        {
            try
            {
                ReferralMemberDetails memberDetails = new ReferralMemberDetails();
                var membership = _customerContext.CustomerEntities.Where(x => x.Reference == referalCode || x.FullName.ToLower() == referalCode.ToLower()).FirstOrDefault();
                if (membership != null)
                {
                    memberDetails.CustomerId = membership.Id;
                    memberDetails.Name = membership.FullName;
                }
                else
                {
                    throw new DomainException("Invalid Referral Code.");
                }
                return memberDetails;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Email = email };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new DomainException(ex.Message);
            }
            catch (Exception ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.Dashboard, Email = email };
                _logger.Error(LoggerMessages.ErrorMessage, ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public IQueryable<CustomerReferralsVm> CustomerReferrals(Guid customerId, string search)
        {
            try
            {
                _logger.Information(CommonConstants.CustomerReferrals_Execution_Started_In_Service);
                var customerReferralData = _customerContext.CustomerEntities.Where(x => x.ReferralCustomerId == customerId || x.Id == customerId).ToList();
                var referredCustomerIds = customerReferralData.Select(x => x.Id).ToList();

                var referrals = (from customer in _customerContext.CustomerEntities.OrderByDescending(x => x.CreatedDate)
                                 where ((referredCustomerIds.Contains(customer.Id) || (customer.ReferralCustomerId.HasValue && referredCustomerIds.Contains(customer.ReferralCustomerId.Value))) || customer.ParentId == customerId || customer.PlacementAccId == customerId) && (search != CommonConstants.Null.ToLower() && search.ToLower() != CommonConstants.all.ToLower() && !string.IsNullOrEmpty(search) ? (customer.FullName.ToLower().Contains(search.ToLower())
                                     || customer.Reference.ToLower().Contains(search.ToLower()) || customer.AccountName.ToLower().Contains(search.ToLower())) : true)
                             && customer.Status == RecordStatus.Active /*&& customer.CommissionMasterId != null*/
                                 select new CustomerReferralsVm
                                 {
                                     Id = customer.Id,
                                     Name = !string.IsNullOrEmpty(customer.AccountName) ? AesEncryptDecrypt.EncryptString(customer.AccountName) : null,
                                     CreatedDate = customer.CreatedDate,
                                 }).Take(5).AsQueryable();

                _logger.Information(CommonConstants.CustomerReferrals_Execution_Completed);
                return referrals;
            }
            catch (DomainException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(CommonConstants.ErrorOccurred_In_CustomerReferrals, ex, additinalproperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.CustomerReferrals };
                _logger.Error(CommonConstants.ErrorOccurred_In_CustomerReferrals, ex, additinalproperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public IQueryable<SponsorDetail> SponsorDetails(Guid? customerId, string search)
        {
            _logger.Information(LoggerMessages.SponsorDetails_Execution_Started_In_Service);
            var parentAccountIds = _customerContext.CustomerEntities.Where(c => c.ParentId == customerId).Select(c => c.Id);
            var sponsorDetails = (from customer in _customerContext.CustomerEntities.OrderBy(x => x.CreatedDate)
                                  where (customerId != null ? (customer.Id == customerId || parentAccountIds.Contains(customer.ParentId.Value)) : true) && customer.MemberShipType != CommonConstants.NpsAccount && customer.Role.ToLower() != CommonConstants.Admin.ToLower() && customer.AccountName != null && (search != CommonConstants.Null.ToLower() && search.ToLower() != CommonConstants.all.ToLower() && !string.IsNullOrEmpty(search) ? (customer.AccountName.ToLower().Contains(search.ToLower())) : true)
                                  select new SponsorDetail
                                  {
                                      Id = customer.Id,
                                      Name = customer.AccountName
                                  }).AsQueryable();
            return sponsorDetails;
        }

        public async Task<string> GenerateJwtToken()
        {
            IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();

            var authorizationHeader = httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))

                throw new DomainException("Invalid Authorization header format");
            var existingJwt = authorizationHeader.Substring("Bearer ".Length).Trim();

            // Step 1: Decode the first JWT token to extract the email
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(existingJwt);
            var web3AccountId = jwtToken.Claims.First(c => c.Type == "sub").Value;
            var customer = await _customerContext.CustomerEntities.FirstOrDefaultAsync(x => x.Web3AccountId == web3AccountId);
            if (customer == null)
            {
                throw new DomainException("Customer not found for the provided Web3 account ID.");
            }
            var ecode = AesEncryptDecrypt.EncryptString("system@yopmail.com");//email
            string idr = AesEncryptDecrypt.EncryptString(customer.Role); // role
            string issuer = "https://devweb3core.artha.work/";
            string audience = "https://devmlmweb3.artha.work/";

            // Step 2: Create new JWT claims
            var claims = new[]
                 {
                    new Claim("idc",AesEncryptDecrypt.EncryptString(customer.Id.ToString())),
                    new Claim("ecode",ecode),
                    new Claim("idr",idr),
                    new Claim("sub",AesEncryptDecrypt.EncryptString(web3AccountId)),
                };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(CommonConnection.TokenEncryptkey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        #endregion Mlm and Blaze

        #region

        public async Task<string> ActivityRegistration(ActivitiesDtos activitiesDto)
        {
            try
            {
                var activity = await _customerContext.activityEntities.FirstOrDefaultAsync(a => a.Id == activitiesDto.Id);
                if (activity != null)
                {
                    Verification verification = JsonConvert.DeserializeObject<Verification>(activity.Payload);
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);

                    await sender.SendMessage(verification);
                }
            }
            catch (Exception ex)
            {
                return "Failed";
            }
            return "Success";
        }

        private void ValidateParameters(Personal personal)
        {
            if (personal == null)
            {
                ArgumentNullException.ThrowIfNull(personal, nameof(personal));
            }


            if (string.IsNullOrEmpty(personal.FirstName))
            {
                throw new DomainException(CustomerConstants.FirstNameRequired);
            }
            if (string.IsNullOrEmpty(personal.LastName))
            {
                throw new DomainException(CustomerConstants.LastNameRequired);
            }
            var decryptedPhoneCode = string.IsNullOrEmpty(personal.PhoneCode) ? personal.PhoneCode : AesEncryptDecrypt.DecryptString(personal.PhoneCode);

            var decryptedPhoneNo = string.IsNullOrEmpty(personal.PhoneNo) ? personal.PhoneNo : AesEncryptDecrypt.DecryptString(personal.PhoneNo);

            var countryIsoTwo = _customerContext.countryEntities.Where(x => x.MobileCode == decryptedPhoneCode).Select(x => x.IsoTwo).FirstOrDefault();
            if (string.IsNullOrEmpty(countryIsoTwo))
            {
                throw new DomainException(CustomerConstants.Invalidphonecode);
            }
            if (!string.IsNullOrEmpty(countryIsoTwo))
            {
                if (!PhoneNumberUtils.IsValid(countryIsoTwo, decryptedPhoneNo ?? string.Empty))
                {
                    throw new DomainException(CustomerConstants.Invalidphonenumber);
                }
            }
            var university = personal.UniversityDetails;

            bool hasUniversityData =
                university != null &&
                (!string.IsNullOrWhiteSpace(university.ApplicantType) ||
                 !string.IsNullOrWhiteSpace(university.ProgramType) ||
                  university.IntendedStartDate.HasValue ||
                 !string.IsNullOrWhiteSpace(university.CurrentUniversity) ||
                 !string.IsNullOrWhiteSpace(university.UniversityOrInstitution) ||
                 !string.IsNullOrWhiteSpace(university.AdditionalMessage) ||
                 !string.IsNullOrWhiteSpace(university.DestinationCountry));

            if (hasUniversityData)
            {
                if (string.IsNullOrWhiteSpace(university.ApplicantType))
                    throw new DomainException(CustomerConstants.ApplicantTypeIsRequired);

                if (string.IsNullOrWhiteSpace(university.ProgramType))
                    throw new DomainException(CustomerConstants.ProgramTypeIsRequired);

                if (!university.IntendedStartDate.HasValue)
                    throw new DomainException(CustomerConstants.IntendedStartDateIsRequired);

                if (string.IsNullOrWhiteSpace(university.CurrentUniversity))
                    throw new DomainException(CustomerConstants.CurrentUniversityIsRequired);

                if (string.IsNullOrWhiteSpace(university.UniversityOrInstitution))
                    throw new DomainException(CustomerConstants.UniversityOrInstitutionIsRequired);

                if (string.IsNullOrWhiteSpace(university.AdditionalMessage))
                    throw new DomainException(CustomerConstants.AdditionalMessageIsRequired);

                if (string.IsNullOrWhiteSpace(university.DestinationCountry))
                    throw new DomainException(CustomerConstants.DestinationCountryIsRequired);
            }

        }

        //public string AdditionalMessage { get; set; }



        private void ValidateBusinessParameters(Business business)
        {
            if (business == null)
            {
                throw new ArgumentNullException(nameof(business), "Business details cannot be null.");
            }


            if (string.IsNullOrEmpty(business.BusinessName))
            {
                throw new DomainException(CustomerConstants.Businessnameisrequired);
            }
            if (business.IncorporationDate == default)
            {
                throw new DomainException(CustomerConstants.InvalidIncorporationDate);
            }
            var decryptedPhoneCode = string.IsNullOrEmpty(business.PhoneCode) ? business.PhoneCode : AesEncryptDecrypt.DecryptString(business.PhoneCode);

            var decryptedPhoneNo = string.IsNullOrEmpty(business.PhoneNo) ? business.PhoneNo : AesEncryptDecrypt.DecryptString(business.PhoneNo);

            var countryIsoTwo = _customerContext.countryEntities.Where(x => x.MobileCode == decryptedPhoneCode).Select(x => x.IsoTwo).FirstOrDefault();
            if (string.IsNullOrEmpty(countryIsoTwo))
            {
                throw new DomainException(CustomerConstants.Invalidphonecode);
            }
            if (!string.IsNullOrEmpty(countryIsoTwo))
            {
                if (!PhoneNumberUtils.IsValid(countryIsoTwo, decryptedPhoneNo ?? string.Empty))
                {
                    throw new DomainException(CustomerConstants.Invalidphonenumber);
                }
            }

        }

        #endregion

        #region Blades
        public async Task<ExperienceBlade> CustomerExperience(string year)
        {

            year = string.IsNullOrEmpty(year) ? DateTime.Now.Year.ToString() : year;
            ExperienceBlade custExp = new ExperienceBlade();
            custExp.Heading = "Customer Experience";
            string connectionString = CommonConnection.DBConnection;
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("[dbo].[Customer_GridBlade]", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@type", year);
            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();
            custExp.Kpis = GetCustomerExperienceKPIData(dr);
            custExp.ExperienceChart = GetExperienceChart(dr, "Customer");
            return custExp;
        }

        private static List<KPI> GetCustomerExperienceKPIData(SqlDataReader dr)
        {
            List<KPI> kpiLst = new List<KPI>();
            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {
                kpiLst = new List<KPI>()
                 {
                      new KPI
                      {
                          Name = "Customers",
                          Value = dt.AsEnumerable().Where(a => a[0] != DBNull.Value).Select(a => a[0].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Approved",
                          Value = dt.AsEnumerable().Where(a => a[2] != DBNull.Value).Select(a => a[2].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Registered",
                          Value = dt.AsEnumerable().Where(a => a[4] != DBNull.Value).Select(a => a[4].ToString()).FirstOrDefault() ?? "0"
                      },
                      new KPI
                      {
                          Name = "Closed",
                          Value = dt.AsEnumerable().Where(a => a[7] != DBNull.Value).Select(a => a[7].ToString()).FirstOrDefault() ?? "0"
                      }
                  };
            }
            return kpiLst;
        }
        private static List<DrillDownMainData> GetExperienceChart(SqlDataReader dr, string type)
        {
            List<DrillDownMainData> mainDataList = new List<DrillDownMainData>();

            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {
                DrillDownMainData maindata = new DrillDownMainData();
                List<DualAxisSeriesData> seriesDataLst = new List<DualAxisSeriesData>();
                DualAxisSeriesData seriesData = new DualAxisSeriesData();
                maindata.name = type == "Customer" ? "Customer Count" : "Cards Count";
                maindata.color = "#52aadb";
                var columnDrillDownList = (from b in dt.AsEnumerable()
                                           group b by b.Field<string>(1) into g
                                           select new
                                           {
                                               Experience = g.Key,
                                               Count = g.Select(r => r.Field<int>(0)).FirstOrDefault()
                                           }).ToList();

                foreach (var columnData in columnDrillDownList)
                {
                    seriesData = new DualAxisSeriesData() { name = columnData.Experience, y = columnData.Count, color = "#52aadb" };
                    seriesDataLst.Add(seriesData);
                }
                maindata.data = seriesDataLst;
                mainDataList.Add(maindata);
            }
            return mainDataList;
        }

        public async Task<MovementBlade> CustomerMovement(string year)
        {

            MovementBlade mvmtBlade = new MovementBlade();
            mvmtBlade.Heading = "Customer Movement";
            string connectionString = CommonConnection.DBConnection;
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("[dbo].[Customer_Movement]", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@type", year);
            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();
            List<DrillDownMainData> maindataList = GetLineChartData(dr);
            mvmtBlade.MovementChart = maindataList;
            return mvmtBlade;
        }

        private static List<DrillDownMainData> GetLineChartData(SqlDataReader dr)
        {
            List<DrillDownMainData> maindataList = new List<DrillDownMainData>();
            DrillDownMainData maindata;
            DataTable dt = new DataTable();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
            {

                var grpaccountList = (from b in dt.AsEnumerable()
                                      group b by new { state = b.Field<string>(1), Month = b.Field<string>(0) } into g
                                      select new
                                      {
                                          State = g.Key.state,
                                      }).Distinct().ToList();

                foreach (var grpaccount in grpaccountList)
                {
                    maindata = new DrillDownMainData();
                    List<DualAxisSeriesData> seriesDataList = new List<DualAxisSeriesData>();
                    maindata.name = grpaccount.State;
                    var lstaccountname = (from b in dt.AsEnumerable()
                                          where b.Field<string>(1) == maindata.name
                                          group b by new { State = b.Field<string>(1), Month = b.Field<string>(0) } into g
                                          select new
                                          {
                                              g.Key.State,
                                              g.Key.Month,
                                              Value = Math.Round(g.Sum(r => Convert.ToDouble(r[2] == DBNull.Value ? 0 : r[2])), 2),
                                          }).Distinct().ToList();

                    DualAxisSeriesData seriesData = null;
                    foreach (var account in lstaccountname)
                    {
                        if (maindata.name == account.State)
                        {
                            seriesData = new DualAxisSeriesData()
                            {
                                name = account.Month,
                                y = account.Value
                            };

                            seriesDataList.Add(seriesData);
                        }
                    }
                    maindata.data = seriesDataList;
                    maindataList.Add(maindata);
                }
            }

            return maindataList;
        }

        public List<YearsLookup> CustomerYearsLu()
        {

            string connectionString = CommonConnection.DBConnection;
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("[dbo].[Customer_Year_Filter]", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);

            var listofDropDownValues = (from row in dt.AsEnumerable()
                                        group row by row.Field<int>(0) into g
                                        select new
                                        {
                                            Name = g.Key
                                        }).Distinct().ToList();
            List<YearsLookup> dropDownList = listofDropDownValues.Select(x =>
               new YearsLookup()
               {
                   Name = x.Name.ToString()
               }
             ).ToList();
            return dropDownList;
        }



        #endregion

        #region ReKyc
        public async Task<CustomerState> RekycStateUpdate(CustomerState customerStatusVm, Guid id)
        {
            _logger.Information(LoggerMessages.StateUpdateExecutionStartedInService, customerStatusVm);
            var customer = await _customerContext.CustomerEntities.Where(a => a.Id == id).FirstOrDefaultAsync();
            if (customer != null)
            {
                string oldKycState = (customer.ReKYC ?? "Uninitialized").ToLowerInvariant();
                string newKycState = (customerStatusVm.State ?? string.Empty).ToLowerInvariant();


                bool isReKycTransition =
                    (oldKycState == "paritalkyc" && newKycState == "forcedkyc") ||
                    (oldKycState == "forcedkyc" && newKycState == "paritalkyc");


                bool isFirstTime = oldKycState == "uninitialized";

                if (isReKycTransition || isFirstTime)
                {
                    customer.ReKYC = customerStatusVm.State;
                    customer.Remarks = customerStatusVm.Remarks;
                    if (newKycState == "forcedkyc")
                        customer.KYCState = "Pending";

                    _customerContext.CustomerEntities.Update(customer);
                    await _customerContext.SaveChangesAsync();

                    var statetitle = customer.AccountType == "Personal" ? "KYC" : "Business" == customer.AccountType ? "KYB" : " ";


                    string title = "Re-KYC";

                    if (newKycState == "forcedkyc")
                    {

                        Nofitications.SendNofitications(
                            customer.Id,
                            title,
                            "Your Re-KYC has been  ForcedKYC.  Re-KYC is required.",
                            CommonConstants.Customer, "Customer");


                        Nofitications.SendNofitications(
                            customer.Id,
                            statetitle,
                            "Your KYC is pending. Please complete Your KYC ",
                            CommonConstants.Customer, "Customer");
                    }
                    else if (newKycState == "partialkyc")
                    {

                        Nofitications.SendNofitications(
                            customer.Id,
                            title,
                            "Your Re-KYC is PartialKYC",
                            CommonConstants.Customer, "Customer");
                    }
                }

            }
            _logger.Information(LoggerMessages.StateUpdateExecutionCompletedInService);
            return customerStatusVm;

        }


        #endregion

        #region History
        public async Task<List<CustomerHistory>> CustomerHistrory(Guid customerId)
        {

            var statusHistories = await _customerContext.statusHistories
         .Where(x => x.TypeId == customerId && x.Type == "Customer")
         .OrderByDescending(x => x.CreatedDate)
         .ToListAsync();

            var customerHistories = statusHistories.Select(sh => new CustomerHistory
            {
                Id = sh.ID,
                CustomerId = sh.TypeId,
                OldState = sh.Status,
                NewState = sh.FromStatus,
                Remarks = sh.Remarks,
                ChangedBy = sh.CreatedBy,
                ChangedAtUtc = sh.CreatedDate ?? DateTime.UtcNow,
                Metadata = sh.PayLoad,
                Type = sh.Type
            }).ToList();

            return customerHistories;

        }
        #endregion

        #region mfa calls

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            request.Email = request.Email != null ? AesEncryptDecrypt.DecryptString(request.Email) : null;
            request.Password = request.Password != null ? AesEncryptDecrypt.DecryptString(request.Password) : null;
            request.UserName = request.UserName != null ? AesEncryptDecrypt.DecryptString(request.UserName) : null;

            //request.Email = request.Email != null ? request.Email : null;
            //request.Password = request.Password != null ? request.Password : null;
            //request.UserName = request.UserName != null ? request.UserName : null;
            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Service, request);
            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Service, request);
            var existingCustomer = await _customerContext.CustomerEntities.AnyAsync(x => x.Email.ToLower() == request.Email.ToLower() || x.UserName.ToLower() == request.UserName);
            if (existingCustomer)
            {
                throw new DomainException(CommonLoggers.Email_Already_In_Use);
            }
            RestResponse tokenResponse = GetAuth0Tokens();
            if (!tokenResponse.IsSuccessful)
            {
                _logger.Error("Failed to obtain Auth0 token. Status: {StatusCode}, Error: {Error}", tokenResponse.StatusCode, tokenResponse.Content);
                throw new DomainException("Failed to get Auth0 token.");
            }
            var payload = new
            {
                // client_id = CommonConnection.Aut0_Client_id,
                client_id = string.IsNullOrWhiteSpace(request.ClientId) ? CommonConnection.Aut0_Mobile_Client_id : request.ClientId,
                email = request.Email,
                password = request.Password,
                username = request.UserName,
                connection = CommonConnection.Aut0_Connection
            };
            string jsonPayload = JsonConvert.SerializeObject(payload);
            var client = new RestClient(CommonConnection.Authority + "dbconnections/signup");
            var restRequest = new RestRequest("", Method.Post);
            restRequest.AddHeader("content-type", "application/json");
            restRequest.AddParameter("application/json", jsonPayload, ParameterType.RequestBody);
            RestResponse signupResponse = client.Execute(restRequest);
            if (signupResponse.IsSuccessful && !string.IsNullOrWhiteSpace(signupResponse.Content))
            {
                var content = JsonConvert.DeserializeObject<JObject>(signupResponse.Content);
                if (content == null || !content.ContainsKey("user_id"))
                {
                    _logger.Error("Registration response does not contain user_id. Raw content: {Content}", signupResponse.Content);
                    throw new DomainException("User ID not returned from Auth0.");
                }
                var userId = content["user_id"]?.ToString();
                if (!string.IsNullOrEmpty(userId))
                {
                    _logger.Information(CommonLoggers.User_registered_successfully_with_userId, userId);
                    //if (request.ReferralCode != null)
                    //{
                    //    var customer = await _customerContext.CustomerEntities.FirstOrDefaultAsync(x => x.Id == request.ReferralCode);
                    //    if (customer != null)
                    //    {
                    //        var signUpCustomer = await _customerContext.CustomerEntities.FirstOrDefaultAsync(x => x.UserId == Guid.Parse(userId));
                    //        if (signUpCustomer != null)
                    //        {
                    //            signUpCustomer.ReferralCode = customer.Id.ToString();
                    //            _customerContext.CustomerEntities.Update(signUpCustomer);
                    //            await _customerContext.SaveChangesAsync();
                    //        }
                    //    }
                    //}
                    _logger.Information(CommonLoggers.Register_Method_Executed_Successfully);
                    return new RegisterResponse { UserId = userId };
                }
                _logger.Error("Registration succeeded but user_id not returned. Raw content: {Content}", signupResponse.Content);
                throw new DomainException("User ID not returned from Auth0.");
            }
            else
            {
                _logger.Error("Failed to register user. Status: {StatusCode}, Error: {Error}", signupResponse.StatusCode, signupResponse.Content);
                throw new DomainException(signupResponse.Content);
            }
        }

        private static RestResponse GetAuth0Tokens()
        {
            Auth0TokenGeneration auth0TokenGeneration = new Auth0TokenGeneration();
            auth0TokenGeneration.client_id = CommonConnection.Aut0_token_Client_id;
            auth0TokenGeneration.client_secret = CommonConnection.Aut0_token_client_secret;
            auth0TokenGeneration.audience = CommonConnection.Authority + "api/v2/";
            auth0TokenGeneration.grant_type = CommonConnection.Aut0_grant_type;
            string output = JsonConvert.SerializeObject(auth0TokenGeneration);
            var client = new RestClient(CommonConnection.Authority + "oauth/token");
            var request = new RestRequest("", Method.Post);
            request.AddHeader("content-type", "application/json");
            request.AddParameter("application/json", output, ParameterType.RequestBody);
            RestResponse response = client.Execute(request);
            return response;
        }

        public async Task<string> LoginAsync(LoginViewModel loginModel)
        {
            var email = loginModel.Email != null ? AesEncryptDecrypt.DecryptString(loginModel.Email) : null;
            var password = loginModel.Password != null ? AesEncryptDecrypt.DecryptString(loginModel.Password) : null;
            //var email = loginModel.Email;
            //var password = loginModel.Password;
            if (!string.IsNullOrEmpty(loginModel.BusinessId))
            {
                var businessId = Guid.Parse(loginModel.BusinessId);

                var customer = await _customerContext.CustomerEntities.Where(x => (x.ReferralCustomerId == businessId && (x.Email.ToLower() == email.ToLower() || x.UserName.ToLower() == email.ToLower())) || (x.Id == businessId && (x.Email.ToLower() == email.ToLower() || x.UserName.ToLower() == email.ToLower()))).AnyAsync();
                if (!customer)
                {
                    throw new DomainException("Wrong email or password");
                }
            }
            string responseContent = null;
            using HttpClient _httpClient = new();
            var payload = new
            {
                grant_type = "password",
                client_id = string.IsNullOrWhiteSpace(loginModel.ClientId) ? CommonConnection.Aut0_Mobile_Client_id : loginModel.ClientId,
                username = email,
                // username = loginModel.Email != null ? loginModel.Email : null,
                password = password,
                // password = loginModel.Password != null ? loginModel.Password : null,
                audience = CommonConnection.Aut0_audience,
                scope = CommonConnection.Aut0_scope,
                connection = CommonConnection.Aut0_Connection
            };
            _logger.Verbose(CommonLoggers.TokenPayLoad, payload);
            _logger.Information(CommonLoggers.TokenPayLoad, payload);
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{CommonConnection.Authority}oauth/token", content);
            responseContent = await response.Content.ReadAsStringAsync();
            _logger.Verbose(CommonLoggers.TokenReponse, responseContent);
            _logger.Information(CommonLoggers.TokenReponse, responseContent);
            return responseContent;
        }
        public async Task<string> LoginAsyncnew(LoginViewModel loginModel)
        {
            var email = loginModel.Email;
            var password = loginModel.Password ;
            //var email = loginModel.Email;
            //var password = loginModel.Password;
            if (!string.IsNullOrEmpty(loginModel.BusinessId))
            {
                var businessId = Guid.Parse(loginModel.BusinessId);

                var customer = await _customerContext.CustomerEntities.Where(x => (x.ReferralCustomerId == businessId && (x.Email.ToLower() == email.ToLower() || x.UserName.ToLower() == email.ToLower())) || (x.Id == businessId && (x.Email.ToLower() == email.ToLower() || x.UserName.ToLower() == email.ToLower()))).AnyAsync();
                if (!customer)
                {
                    throw new DomainException("Wrong email or password");
                }
            }
            string responseContent = null;
            using HttpClient _httpClient = new();
            var payload = new
            {
                grant_type = "password",
                client_id = string.IsNullOrWhiteSpace(loginModel.ClientId) ? CommonConnection.Aut0_Mobile_Client_id : loginModel.ClientId,
                username = email,
                // username = loginModel.Email != null ? loginModel.Email : null,
                password = password,
                // password = loginModel.Password != null ? loginModel.Password : null,
                audience = CommonConnection.Aut0_audience,
                scope = CommonConnection.Aut0_scope,
                connection = CommonConnection.Aut0_Connection
            };
            _logger.Verbose(CommonLoggers.TokenPayLoad, payload);
            _logger.Information(CommonLoggers.TokenPayLoad, payload);
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{CommonConnection.Authority}oauth/token", content);
            responseContent = await response.Content.ReadAsStringAsync();
            _logger.Verbose(CommonLoggers.TokenReponse, responseContent);
            _logger.Information(CommonLoggers.TokenReponse, responseContent);
            return responseContent;
        }

        public async Task<string> TokenassocMfa(Mfaassociate mfaassociate)
        {
            using HttpClient _httpClient = new();
            var payload = new
            {
                authenticator_types = new[] { "otp" },
            };
            _logger.Verbose(CommonLoggers.TokenassocMfaPayLoad, payload);
            _logger.Information(CommonLoggers.TokenassocMfaPayLoad, payload);
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", mfaassociate.mfaToken);
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{CommonConnection.Authority}mfa/associate", content);
            var responseContent = await response.Content.ReadAsStringAsync();
            _logger.Verbose(CommonLoggers.TokenassocMfaReponse, payload);
            _logger.Information(CommonLoggers.TokenassocMfaReponse, payload);
            return responseContent;
        }

        public async Task<string> TokenMfa(MfaToken mfaToken)
        {
            using HttpClient _httpClient = new();
            var payload = new
            {
                grant_type = "http://auth0.com/oauth/grant-type/mfa-otp",
                //  client_id = CommonConnection.Aut0_Mobile_Client_id,
                client_id = string.IsNullOrWhiteSpace(mfaToken.ClientId) ? CommonConnection.Aut0_Mobile_Client_id : mfaToken.ClientId,
                mfa_token = mfaToken.mfa_token,
                otp = mfaToken.otp != null ? AesEncryptDecrypt.DecryptString(mfaToken.otp) : null
                //otp = mfaToken.otp != null ? mfaToken.otp : null
            };
            _logger.Verbose(CommonLoggers.TokenMfaPayLoad, payload);
            _logger.Information(CommonLoggers.TokenMfaPayLoad, payload);
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{CommonConnection.Authority}oauth/token", content);
            var responseContent = await response.Content.ReadAsStringAsync();
            _logger.Verbose(CommonLoggers.TokenMfaReponse, payload);
            _logger.Information(CommonLoggers.TokenMfaReponse, payload);
            return responseContent;
        }

        public string Forgotpassword(ForgotPassword forgotPassword)
        {
            string customerEmail = AesEncryptDecrypt.DecryptString(forgotPassword?.Email);
            // string customerEmail = forgotPassword?.Email;
            var customer = _customerContext.CustomerEntities.Where(c => c.Email.ToLower() == customerEmail.ToLower()).FirstOrDefault();
            if (customer != null)
            {
                ResetPassword resetPassword = new ResetPassword();
                //resetPassword.client_id = CommonConnection.Aut0_Mobile_Client_id;
                resetPassword.client_id = string.IsNullOrWhiteSpace(forgotPassword.ClientId) ? CommonConnection.Aut0_Mobile_Client_id : forgotPassword.ClientId;
                resetPassword.connection = CommonConnection.Aut0_Connection;
                resetPassword.email = customer.Email;
                string output = JsonConvert.SerializeObject(resetPassword);
                _logger.Verbose(CommonLoggers.ForgotRequestPassword, output);
                _logger.Information(CommonLoggers.ForgotRequestPassword, output);
                var client = new RestClient(CommonConnection.Authority + "dbconnections/change_password");
                var request = new RestRequest("", Method.Post);
                request.AddHeader("content-type", "application/json");
                request.AddParameter("application/json", output, ParameterType.RequestBody);
                var response = client.Execute(request);
                _logger.Verbose(CommonLoggers.ForgotResponsePassword, response.Content);
                _logger.Information(CommonLoggers.ForgotResponsePassword, response.Content);
                if (response.IsSuccessful)
                {
                    _logger.Information(CommonLoggers.PasswordResetRequestSuccessful, new { CustomerId = customerEmail });
                    return "Sucess";
                }
                else
                {
                    _logger.Fatal(CommonLoggers.PasswordResetRequestFailed, new { CustomerId = customerEmail, ResponseContent = response.Content });
                    return "Failed";
                }
            }
            else
            {
                throw new DomainException("There is no Account Found");
            }
        }
        public async Task<List<KycKybSummary>> KycKybList(string? status, string? type, string country, DateTime? fromDate = null, DateTime? toDate = null)
        {
            _logger.Verbose(CommonLoggers.KycKybList_Came_In_Service);
            _logger.Debug(CommonLoggers.KycKybList_Came_In_Service);
            var customerData = await _customerContext.CustomerEntities
                                   .Where(x =>
                                       (string.IsNullOrEmpty(status) || (x.State != null && x.State.ToLower() == status.ToLower())) &&
                                       (string.IsNullOrEmpty(type) || (x.AccountType != null && x.AccountType.ToLower() == type.ToLower())) &&
                                       (string.IsNullOrEmpty(country) || (x.Country != null && x.Country.ToLower() == country.ToLower())) &&
                                       (!fromDate.HasValue || x.CreatedDate >= fromDate.Value) &&
                                       (!toDate.HasValue || x.CreatedDate <= toDate.Value.AddDays(1).AddTicks(-1))
                                   )
                                   .OrderByDescending(x => x.CreatedDate)
                                   .Select(x => new KycKybSummary
                                   {
                                       CustomerId = x.Id.ToString(),
                                       CustomerName = x.FullName,
                                       Type = x.AccountType,
                                       //Info = x.Info,
                                       Email = x.Email,
                                       Country = x.Country,
                                       Status = x.State,
                                       SubmittedOn = x.CreatedDate,
                                       //ReviewedOn = x.ReviewedOn,
                                       //ReviewedBy = x.ReviewedBy,
                                       RiskLevel = x.RiskLevel,
                                       //Action = x.Action
                                   }).ToListAsync();
            _logger.Information(CommonLoggers.KycKybListCompleted);
            return customerData;
        }




        public IQueryable<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.Ubo> GetCompanyUboDetails(Guid customerId, string type)
        {
            try
            {

                var rawData = (from customer in _customerContext.CustomerEntities
                               from userprofile in _customerContext.userProfileEntities
                               where (customer.Id == userprofile.ExternalUserId || customer.UserId == userprofile.ExternalUserId)
                                     && customer.Id == customerId

                               join companyInfo in _customerContext.CompanyInformation.Where(x => x.IsDefault == true)
                                   on userprofile.Id equals companyInfo.UserProfileId into companyJoin
                               from companyInfo in companyJoin.DefaultIfEmpty()

                               join uboDetails in _customerContext.companyBeneficiaries
                                   on companyInfo.Id equals uboDetails.CompanyInfoId into uboJoin
                               from uboDetails in uboJoin.DefaultIfEmpty()

                               join idType in _customerContext.customerIdTypesEntities
                                   on uboDetails.Id equals idType.TypeId into idTypeJoin
                               from idType in idTypeJoin.DefaultIfEmpty()

                               select new { uboDetails, idType })
          .AsEnumerable()
          .Where(x => x.uboDetails != null &&
                    x.uboDetails.Type.ToLower() == type.ToLower())
          .ToList();



                var ubos = rawData
                    .Select(x => MapToUbo(x.uboDetails, x.idType))
                    .OrderBy(x => x.CreatedDate)
                    .AsQueryable();
                return ubos;

            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.Ubo MapToUbo(CompanyBeneficiaries ubo, CustomerIdTypesEntity idType)
        {
            return new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.Ubo
            {
                Id = ubo.Id,
                FirstName = ubo.FirstName,
                LastName = ubo.LastName,
                MiddleName = ubo.MiddleName,
                Dob = !string.Equals(ubo.SubType, CustomerConstants.Company, StringComparison.OrdinalIgnoreCase) && ubo.Dob != null
                      ? ubo.Dob : null,
                PhoneNumber = ubo.PhoneNo != null ? AesEncryptDecrypt.EncryptString(ubo.PhoneNo) : null,
                UboPosition = ubo.SubType,
                CreatedDate = ubo.CreatedDate,
                PhoneCode = ubo.PhoneCode != null ? AesEncryptDecrypt.EncryptString(ubo.PhoneCode) : null,
                PositionWithCompany = ubo.BeneficairyType,
                Email = ubo.Email != null ? AesEncryptDecrypt.EncryptString(ubo.Email) : null,
                Country = ubo.Country,
                CompanyName = ubo.CompanyName,
                RegistrationNumber = ubo.RegistrationNumber != null ? AesEncryptDecrypt.EncryptString(ubo.RegistrationNumber) : null,
                DateOfRegistration = string.Equals(ubo.SubType, CustomerConstants.Company, StringComparison.OrdinalIgnoreCase) && ubo.Dob != null
                      ? ubo.Dob : null,
                Note = ubo.Remarks,
                ShareHolderPercentage = ubo.ShareHolderPercentage,
                DocDetails = new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.UboDocDetails
                {
                    Id = idType?.Id ?? Guid.Empty,
                    FrontImage = idType?.ProfilePicFront,
                    Type = idType?.IdType,
                    Number = idType?.IdNumber != null ? AesEncryptDecrypt.EncryptString(idType.IdNumber) : null,
                    ExpiryDate = idType?.DocExpiryDate,
                    BackImage = idType?.ProfilePicBack,
                    ProfileImage = idType?.ProfileImage
                }
            };
        }
        public async Task<KycInfoData> CustomerKycInfomation(Guid customerId)
        {
            var customerKyc = new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KycInfoData();
            customerKyc.OverviewSection = await KycDetails(customerId);
            customerKyc.KYC = await GetKycDocDetails(customerId);
            customerKyc.KYB = await KybDetails(customerId);
            customerKyc.VerificationSection = await VerificationSectionDetails(customerId);
            return customerKyc ?? new KycInfoData();
        }

        public async Task<VerificationSectionDetails> VerificationSectionDetails(Guid customerId)
        {
            var verificationSection = await (from customer in _customerContext.CustomerEntities
                                             where customer.Id == customerId
                                             select new VerificationSectionDetails
                                             {
                                                 ReviewerName = customer.FullName,
                                                 ReviewDate = customer.CreatedDate,
                                                 VerificationStatus = customer.State
                                             }).FirstOrDefaultAsync();

            return verificationSection ?? new VerificationSectionDetails();
        }



        public async Task<List<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KycDocument>> GetKycDocDetails(Guid customerId)
        {
            var kycIdTypes = await (from idTypes in _customerContext.customerIdTypesEntities
                                    join customer in _customerContext.CustomerEntities
                                        on idTypes.UserId equals customer.UserId
                                    where customer.Id == customerId && idTypes.IsDefault == true
                                    select new
                                    {
                                        Id = idTypes.Id,
                                        FullName = customer.FullName,
                                        DateOfBirth = customer.DOB,
                                        FrontImage = idTypes.ProfilePicFront,
                                        HandHoldingImage = idTypes.HandHoldCardImage,
                                        BackDocImage = idTypes.BackDocImage,
                                        SingatureImage = idTypes.Signature,
                                        IdType = idTypes.IdType,
                                        SelfieImage = idTypes.ProfileImage,
                                        ExpiryDate = idTypes.DocExpiryDate,
                                        Number = idTypes.IdNumber,
                                        VerificationResult = customer.State,
                                        CustomerId = customer.Id
                                    }).ToListAsync();

            var addresses = await _customerContext.AddressEntities
                .Where(a => a.CustomerId == customerId)
                .Select(a => new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.Address
                {
                    Street = a.AddressLine1,
                    City = a.City,
                    State = a.State,
                    ZIPCode = a.PostalCode,
                    Country = a.Country
                }).ToListAsync();

            var result = kycIdTypes.Select(doc => new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KycDocument
            {
                Id = doc.Id,
                FullName = doc.FullName,
                DateOfBirth = doc.DateOfBirth,
                FrontImage = doc.FrontImage,
                HandHoldingImage = doc.HandHoldingImage,
                BackDocImage = doc.BackDocImage,
                SingatureImage = doc.SingatureImage,
                DocumentType = !string.IsNullOrWhiteSpace(doc.IdType)
                    ? AesEncryptDecrypt.EncryptString(doc.IdType)
                    : null,
                SelfieImage = doc.SelfieImage,
                Number = doc.Number,
                VerificationResult = doc.VerificationResult,
                addresses = addresses
            }).ToList();

            return result ?? new List<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KycDocument>();
        }

        public async Task<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CustomerKyc> KycDetails(Guid customerId)
        {
            var kycDetails = new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CustomerKyc();
            var customer = await _customerContext.CustomerEntities
                .Where(x => x.Id == customerId)
                .FirstOrDefaultAsync();

            if (customer != null)
            {
                var userProfile = await _customerContext.userProfileEntities
                    .Where(x => x.ExternalUserId == customer.Id || x.ExternalUserId == customer.UserId)
                    .FirstOrDefaultAsync();

                var customerAddress = await _customerContext.AddressEntities
                    .Where(x => x.CustomerId == customer.Id && x.IsDefault == true)
                    .FirstOrDefaultAsync();

                if (string.Equals(customer.AccountType, CustomerConstants.Business, StringComparison.OrdinalIgnoreCase))
                {
                    kycDetails = FillKycDetails(kycDetails, userProfile, customer);
                }
                if (string.Equals(customer.AccountType, CustomerConstants.Personal, StringComparison.OrdinalIgnoreCase))
                {
                    kycDetails = FillKycDetails(kycDetails, userProfile, customer);
                }

            }
            return kycDetails;
        }

        private static NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CustomerKyc FillKycDetails(NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CustomerKyc kycDetails, NeoBankContainers.Services.Core.API.Modules.Customer.Entities.UserProfileEntity? userProfile, CustomerEntity? customer)
        {

            kycDetails.Id = customer?.Id ?? kycDetails.Id;
            kycDetails.CustomerName = customer.FullName;
            kycDetails.VerificationType = customer?.AccountType;
            kycDetails.CustomerID = customer?.Reference;
            kycDetails.SubmittedOn = customer?.CreatedDate;
            kycDetails.CurrentStatus = customer?.State ?? kycDetails.CurrentStatus;
            kycDetails.RiskLevel = customer?.RiskLevel;
            kycDetails.PhoneNo = customer.PhoneNo;
            kycDetails.Email = customer?.Email;
            kycDetails.Country = customer?.Country;

            return kycDetails;
        }

        private async Task<KybSection?> GetKybSectionAsync(Guid customerId)
        {
            var business = await _customerContext.CustomerEntities
                .Where(b => b.Id == customerId)
                .Select(b => new KybSection
                {
                    BusinessName = b.BusinessName,
                    //RegistrationNumber = b.RegistrationNumber,
                    //BusinessType = b.BusinessType,
                    //RegistrationCountry = b.RegistrationCountry,
                    //TaxIdOrVatNumber = b.TaxId,
                    //WebsiteUrl = b.WebsiteUrl,
                    AmlSanctionResult = b.AMLStatus
                })
                .FirstOrDefaultAsync();


            // Fetch related info (UBOs, Directors, etc.)
            //business.UboList = await _kycContext.UboEntities
            //    .Where(u => u.CustomerId == customerId)
            //    .Select(u => new UboDetail
            //    {
            //        Name = u.Name,
            //        OwnershipPercentage = u.Percentage,
            //        Nationality = u.Nationality
            //    }).ToListAsync();

            //business.Directors = await _kycContext.DirectorEntities
            //    .Where(d => d.CustomerId == customerId)
            //    .Select(d => new DirectorDetail
            //    {
            //        Name = d.Name,
            //        Role = d.Role,
            //        IdProof = d.IdProof
            //    }).ToListAsync();

            //business.UploadedDocuments = await _kycContext.Documents
            //    .Where(d => d.CustomerId == customerId && d.FileType == "BusinessDoc")
            //    .Select(d => new DocumentFile
            //    {
            //        FileName = d.FileName,
            //        FileUrl = d.FilePath,
            //        FileType = d.FileType
            //    }).ToListAsync();

            return business;
        }


        public async Task<bool> CustomerType(Guid customerId)
        {
            string businessType = CustomerConstants.Business.ToLower();
            var isBusiness = await _customerContext.CustomerEntities.Where(x => x.Id == customerId && x.AccountType != null && x.AccountType.ToLower() == businessType).AnyAsync();
            return isBusiness;
        }

        public async Task<KybData> CompanyKybDetails(Guid customerId)
        {
            KybData kyb = new();
            kyb.OverviewSection = await KycDetails(customerId);
            kyb.KYC = await GetKycDocDetails(customerId);
            kyb.KYB = await KybDetails(customerId);
            var ubos = GetCompanyUboDetails(customerId, CustomerConstants.Ubo);
            var directors = GetCompanyUboDetails(customerId, CustomerConstants.Director);
            var shareholder = GetCompanyUboDetails(customerId, CustomerConstants.Shareholder);
            var representative = GetCompanyUboDetails(customerId, CustomerConstants.Representative);
            kyb.VerificationSection = await VerificationSectionDetails(customerId);
            kyb.Ubos = ubos
    .Where(x =>
        x.DocDetails != null &&
        (
            (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
            (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
        )
        || x.DocDetails == null || x.DocDetails.Type == null
    )
    .ToList();

            kyb.Directors = directors
                .Where(x =>
                    x.DocDetails != null &&
                    (
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
                    )
                    || x.DocDetails == null || x.DocDetails.Type == null
                )
                .ToList();

            kyb.Shareholder = shareholder
                .Where(x =>
                    x.DocDetails != null &&
                    (
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
                    )
                    || x.DocDetails == null || x.DocDetails.Type == null
                )
                .ToList();

            kyb.Representative = representative
                .Where(x =>
                    x.DocDetails != null &&
                    (
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "PASSPORT".ToLower()) ||
                        (x.DocDetails.Type != null && x.DocDetails.Type.ToLower() == "national id")
                    )
                    || x.DocDetails == null || x.DocDetails.Type == null
                )
                .ToList();
            var accountType = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).Select(x => x.AccountType).FirstOrDefaultAsync();
            accountType = accountType?.ToLower();
            return kyb ?? new KybData();
        }

        //public async Task<List<KybData>> KybDetails(Guid customerId)
        //{
        //    NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CompanyKyb kybDetails = new();
        //    var customer = await _customerContext.CustomerEntities.FirstOrDefaultAsync(x => x.Id == customerId);
        //    var kybList = new List<KybData>();

        //    if (customer != null && string.Equals(customer.AccountType, CustomerConstants.Business, StringComparison.OrdinalIgnoreCase))
        //    {
        //        var userProfile = await _customerContext.userProfileEntities
        //            .FirstOrDefaultAsync(x => x.ExternalUserId == customer.Id || x.ExternalUserId == customer.UserId);

        //        if (userProfile != null)
        //        {
        //            var companyDetails = await _customerContext.CompanyInformation
        //                .FirstOrDefaultAsync(x => x.UserProfileId == userProfile.Id && x.IsDefault == true);

        //            if (companyDetails != null)
        //            {
        //                FillKybProfileDetails(kybDetails, userProfile, companyDetails, customer);

        //                // ... your existing KYB document query logic ...

        //                var encryptedRegistrationNumber = EncryptUserKybDetails(kybDetails.RegistrationNumber);
        //                kybDetails.RegistrationNumber = encryptedRegistrationNumber;

        //                var singleKyb = new KybData
        //                {
        //                    //BusinessCustomerDetails = kybDetails,
        //                    BusinessName = customer?.FullName,
        //                    RegistrationNumber = encryptedRegistrationNumber,
        //                    //WebsiteURL = companyDetails?.WebsiteUrls,
        //                    Country = companyDetails?.Country,
        //                    BusinessType = customer?.AccountType
        //                };

        //                kybList.Add(singleKyb);
        //            }
        //        }
        //    }

        //    return kybList;
        //}


        public async Task<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CompanyKyb> KybDetails(Guid customerId)
        {
            NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CompanyKyb kybDetails = new();
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null && string.Equals(customer.AccountType, CustomerConstants.Business, StringComparison.OrdinalIgnoreCase))
            {
                var userProfile = await _customerContext.userProfileEntities.Where(x => x.ExternalUserId == customer.Id || x.ExternalUserId == customer.UserId).FirstOrDefaultAsync();
                if (userProfile != null)
                {

                    var companyDetails = await _customerContext.CompanyInformation.Where(x => x.UserProfileId == userProfile.Id && x.IsDefault == true).FirstOrDefaultAsync();
                    if (companyDetails != null)
                    {
                        FillKybProfileDetails(kybDetails, userProfile, companyDetails, customer);


                        List<NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KybDocuments> kybDocs = await (from ids in _customerContext.customerIdTypesEntities
                                                                                                                           where ids.TypeId == companyDetails.Id && ids.IsDefault == true
                                                                                                                           select new NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.KybDocuments
                                                                                                                           {
                                                                                                                               Id = ids.Id,
                                                                                                                               DocType = ids.IdType,
                                                                                                                               Url = ids.Url ?? ids.ProfilePicFront ?? ids.ProfileImage,
                                                                                                                               Recorder = ids.Recorder
                                                                                                                           }).OrderBy(x => x.Recorder).ToListAsync();
                        kybDetails.kybDocs = kybDocs;
                    }


                }
                else
                {
                    if (userProfile != null)
                    {
                        var companyDetails = await _customerContext.CompanyInformation.FirstOrDefaultAsync(x => x.UserProfileId == userProfile.Id);
                        if (companyDetails != null)
                        {
                            FillKybProfileDetails(kybDetails, userProfile, companyDetails, customer);
                        }
                    }

                }
            }

            var encryptedRegistrationNumber = EncryptUserKybDetails(

                kybDetails.RegistrationNumber
            );


            kybDetails.RegistrationNumber = encryptedRegistrationNumber;
            return kybDetails;
        }
        private static void FillKybProfileDetails(NeoBankContainers.Services.Core.API.Modules.Customer.ViewModel.CompanyKyb kybDetails, NeoBankContainers.Services.Core.API.Modules.Customer.Entities.UserProfileEntity userProfile, CompanyInformation? companyDetails, CustomerEntity customer)
        {
            kybDetails.Id = userProfile.Id;
            kybDetails.CompanyName = userProfile.FullName ?? customer.BusinessName;
            kybDetails.RegistrationNumber = companyDetails?.RegistrationNumber;
            kybDetails.DateOfRegistration = companyDetails?.DateofIncorporation ?? customer.IncorporationDate;
            kybDetails.Country = companyDetails.Country;

        }
        private static string? EncryptUserKybDetails(string? registrationNumber)
        {
            return registrationNumber != null
                ? AesEncryptDecrypt.EncryptString(registrationNumber)
                : null;
        }



        public async Task<string> PooledAccountSatus(string type, Guid id)
        {
            var customer = await _customerContext.CustomerEntities
                .FirstOrDefaultAsync(x => x.Id == id);

            if (customer == null)
            {
                _logger.Error("Customer with ID {CustomerId} not found.", id);
                return "Customer not found.";
            }
            var bankAccounts = await _customerContext.CustomerWallets
                .Where(x => x.CustomerId == customer.Id && x.Type.ToLower() == "banks")
                .ToListAsync();
            if (bankAccounts != null && bankAccounts.Count > 0 && type.ToLower() == "enabled")
            {
                _logger.Warning("Pooled account enable request blocked for CustomerId {CustomerId} because bank accounts exist.", id);
                throw new DomainException("Pooled Accounts cannot be enabled because the customer already has Bank Accounts.");
            }
            customer.PooledAccount = type;
            _customerContext.CustomerEntities.Update(customer);
            await _customerContext.SaveChangesAsync();

            return "Ok";
        }

        public async Task<string> AgentDocuments(StudentDocuments studentDocuments)
        {
            _logger.Information(CommonConstants.UpdateAgentDocumentsStatedInCustomerApplicationService, studentDocuments);
            var customerExists = await _customerContext.CustomerEntities.FirstOrDefaultAsync(x => x.Id == studentDocuments.Id);
            if (customerExists == null)
                throw new DomainException(CommonConstants.StudentNotFound);
            studentDocuments.Documents.ForEach(p => p.Id = Guid.NewGuid());
            var lstDocuments = System.Text.Json.JsonSerializer.Serialize(studentDocuments);
            await SaveOrUpdateDocuments(customerExists, lstDocuments, studentDocuments);
            SaveAndUpdateDocumentState(customerExists);
            await _customerContext.SaveChangesAsync();
            _logger.Information(CommonConstants.UpdateAgentDocumentsCompletedInCustomerApplicationService);

            return CommonConstants.DocumentsUploadedSuccessfully;

        }

        private void SaveAndUpdateDocumentState(CustomerEntity customerExists)
        {
            if (customerExists == null)
            {
                CustomerEntity customer = new CustomerEntity();
                customer.DocumentState = "Submitted";
                _customerContext.CustomerEntities.Add(customer);
            }
            else
            {
                customerExists.DocumentState = "Submitted";
                _customerContext.CustomerEntities.Update(customerExists);
            }
        }

        private async Task SaveOrUpdateDocuments(CustomerEntity customerExists, string lstDocuments, StudentDocuments studentDocuments)
        {
            var university = await _customerContext.universityDetails.Where(x => x.CustomerId == studentDocuments.Id).FirstOrDefaultAsync();

            if (university == null)
            {
                var newUniversity = new UniversityDetails
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerExists.Id,
                    Documents = lstDocuments,
                };
                _customerContext.universityDetails.Add(newUniversity);
            }
            else
            {
                university.Documents = lstDocuments;
                _customerContext.universityDetails.Update(university);
            }
        }


        public async Task<string> DocumentApprove(ApproveDocuments approveDocuments)
        {
            _logger.Information(CommonConstants.DocumentApproveStartedInCustomerApplicationService, approveDocuments);
            var customer = await _customerContext.CustomerEntities.Where(x => x.Id == approveDocuments.Id).FirstOrDefaultAsync();
            if (customer == null)
            {
                throw new DomainException(CommonConstants.Customer_Not_Found);
            }
            var docs = await _customerContext.universityDetails.Where(x => x.CustomerId == approveDocuments.Id).Select(x => x.Documents).FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(docs))
            {
                throw new DomainException(CommonConstants.DocumentsNotFound);
            }
            customer.DocumentState = approveDocuments.State;
            _customerContext.CustomerEntities.Update(customer);
            await _customerContext.SaveChangesAsync();
            _logger.Information(CommonConstants.DocumentApproveCompletedInCustomerApplicationService, approveDocuments);
            Nofitications.SendNofitications(customer.Id, CommonConstants.StudentDocuments, $"Your documents has been {customer.DocumentState} ", CommonConstants.StudentDocuments, CommonConstants.Student);
            return CommonConstants.DocumentApprovedSuccessfully;
        }

        public async Task<RegisterResponse> RegistrationAsync(RegisterRequest request)
        {

            //   RegisterRequest decryptedRequest = DecryptingModel(request);
            var token = CommonConnection.RefferalToken;
            request.Email = request.Email != null ? EncryptDecrypt.DecryptData(request.Email, token) : null;
            request.Password = request.Password != null ? EncryptDecrypt.DecryptData(request.Password, token) : null;
            request.UserName = request.UserName != null ? EncryptDecrypt.DecryptData(request.UserName, token) : null;
            //request.ReferralCode = request.ReferralCode != null ? EncryptDecrypt.DecryptData(request.ReferralCode, token) : null;
            request.referral_id = request.referral_id;

            var id = await _customerContext.CustomerEntities.Where(x => x.Reference == request.referral_id).Select(x=>x.Id).FirstOrDefaultAsync();
            if (id == null)
            {
                throw new DomainException($"Invalid referral code: {request.referral_id}");
            }

            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Service, request);
            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Service, request);

            var existingCustomer = await _customerContext.CustomerEntities.AnyAsync(x => x.Email.ToLower() == request.Email.ToLower() || x.UserName.ToLower() == request.Email.ToLower());
            if (existingCustomer)
            {
                throw new DomainException(CommonLoggers.Email_Already_In_Use);
            }
            RestResponse tokenResponse = GetAuth0Tokens();
            if (!tokenResponse.IsSuccessful)
            {
                _logger.Error("Failed to obtain Auth0 token. Status: {StatusCode}, Error: {Error}", tokenResponse.StatusCode, tokenResponse.Content);
                throw new DomainException("Failed to get Auth0 token.");
            }
            var payload = new
            {
               
                client_id = string.IsNullOrWhiteSpace(request.ClientId) ? CommonConnection.Aut0_Mobile_Client_id : request.ClientId,
                email = request.Email,
                password = request.Password,
                username = request.UserName,
                connection = CommonConnection.Aut0_Connection,
                captcha = request.captcha_token
            };
            string jsonPayload = JsonConvert.SerializeObject(payload);
            var client = new RestClient(CommonConnection.Authority + "dbconnections/signup");
            var restRequest = new RestRequest("", Method.Post);
            restRequest.AddHeader("content-type", "application/json");
            restRequest.AddParameter("application/json", jsonPayload, ParameterType.RequestBody);
            RestResponse signupResponse = client.Execute(restRequest);
            if (signupResponse.IsSuccessful && !string.IsNullOrWhiteSpace(signupResponse.Content))
            {
                var content = JsonConvert.DeserializeObject<JObject>(signupResponse.Content);
                if (content == null || !content.ContainsKey("user_id"))
                {
                    _logger.Error("Registration response does not contain user_id. Raw content: {Content}", signupResponse.Content);
                    throw new DomainException("User ID not returned from Auth0.");
                }
                var userId = content["user_id"]?.ToString();
                if (!string.IsNullOrEmpty(userId))
                {
                    _logger.Information(CommonLoggers.User_registered_successfully_with_userId, userId);
                    var existcustomer = await _customerContext.CustomerEntities.Where(x => x.Email.ToLower() == request.Email.ToLower()).FirstOrDefaultAsync();
                    if (existcustomer != null)
                    {
                        existcustomer.ReferralCustomerId = id;
                        _customerContext.CustomerEntities.Update(existcustomer);
                        await _customerContext.SaveChangesAsync();
                    }
                    _logger.Information(CommonLoggers.Register_Method_Executed_Successfully);
                    return new RegisterResponse { UserId = userId };
                }
                _logger.Error("Registration succeeded but user_id not returned. Raw content: {Content}", signupResponse.Content);
                throw new DomainException("User ID not returned from Auth0.");
            }
            else
            {
                _logger.Error("Failed to register user. Status: {StatusCode}, Error: {Error}", signupResponse.StatusCode, signupResponse.Content);
                throw new DomainException(signupResponse.Content);
            }
        }

        public async Task<RegisterResponse> RegistrationAsyncnew(RegisterRequest request)
        {
           
            //   RegisterRequest decryptedRequest = DecryptingModel(request);
            var token = CommonConnection.RefferalToken;
            request.Email = request.Email != null ? EncryptDecrypt.DecryptData(request.Email, token) : null;
            request.Password = request.Password != null ? EncryptDecrypt.DecryptData(request.Password, token) : null;
            request.UserName = request.UserName != null ? EncryptDecrypt.DecryptData(request.UserName, token) : null;
            //request.ReferralCode = request.ReferralCode != null ? EncryptDecrypt.DecryptData(request.ReferralCode, token) : null;
            request.referral_id = request.referral_id;

            var id = await _customerContext.CustomerEntities.Where(x => x.Reference == request.referral_id).Select(x => x.Id).FirstOrDefaultAsync();
            if (id == null)
            {
                throw new DomainException($"Invalid referral code: {request.referral_id}");
            }

            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Service, request);
            _logger.Verbose(CommonLoggers.Register_Method_Request_Came_In_Service, request);

            var existingCustomer = await _customerContext.CustomerEntities.AnyAsync(x => x.Email.ToLower() == request.Email.ToLower() || x.UserName.ToLower() == request.Email.ToLower());
            if (existingCustomer)
            {
                throw new DomainException(CommonLoggers.Email_Already_In_Use);
            }
            Guid userId = Guid.NewGuid();
            InsertAspNetUsers(request, userId);
            CustomerEntity customerEntity = InsertCustomer(request, userId, id);

            InsertASPnetUserClaims(customerEntity);
            await _customerContext.SaveChangesAsync();
            try
            {
                    LoginViewModel login = new LoginViewModel();
                    login.Email = request.Email;
                    login.Password = request.Password;
                  await  LoginAsyncnew(login);
                VerifyEmail(customerEntity.Id);
            }
            catch
            {

            }
            RegisterResponse res = new RegisterResponse();
            res.UserId = userId.ToString();
            return res;
            
           
        }
        private void InsertAspNetUsers(RegisterRequest request,Guid id)
        {

            AspNetUsersEntity aspNetUsers = new AspNetUsersEntity();
            aspNetUsers.Id = id.ToString();
            aspNetUsers.UserName = request.UserName;
            aspNetUsers.NormalizedUserName = request.UserName?.ToUpper() ?? string.Empty;
            aspNetUsers.Email = request.Email;
            aspNetUsers.EmailConfirmed = false;
            aspNetUsers.NormalizedEmail = request.Email?.ToUpper() ?? string.Empty;
            aspNetUsers.PhoneNumber = null;
            var hash = GeneratePassword(request.Password);
            aspNetUsers.PasswordHash = hash.Hash;
            aspNetUsers.TwoFactorEnabled = true;
            aspNetUsers.PhoneNumberConfirmed = false;
            _customerContext.AspNetUsersEntities.Add(aspNetUsers);
         
        }
        public PassHash GeneratePassword(string password)
        {
            PassHash hash = new PassHash();
            hash.Hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 10);
            return hash;
        }

        private CustomerEntity InsertCustomer(RegisterRequest request, Guid id, Guid refCutomerId)
        {
            CustomerEntity customerEntity = new CustomerEntity();
            customerEntity.Id = Guid.NewGuid();
            customerEntity.UserId = id;
            customerEntity.Email = request.Email;
            customerEntity.Role = "Customer";
            customerEntity.State = "Registered";
            customerEntity.ReferralCode = request.referral_id;
            customerEntity.CreatedDate = DateTime.UtcNow;
            customerEntity.ReferralCustomerId = refCutomerId;
            customerEntity.Status = RecordStatus.Active;
            customerEntity.UserName = request.UserName;
            _customerContext.CustomerEntities.Add(customerEntity);
            return customerEntity;
        }
        private void InsertASPnetUserClaims(CustomerEntity customerEntity)
        {
            var custRole = customerEntity.Role.ToLower();
            string encryptedemail = AesEncryptDecrypt.EncryptClaims(customerEntity.Email);
            string role = AesEncryptDecrypt.EncryptClaims(custRole);
            string custid = AesEncryptDecrypt.EncryptClaims(customerEntity.Id.ToString());

            AspNetUserClaimsEntity userClaims = new AspNetUserClaimsEntity();
            userClaims.UserId = customerEntity.UserId.ToString();
            userClaims.ClaimValue = custid;
            userClaims.ClaimType = "idc";
            _customerContext.Entry(userClaims).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(userClaims);

            AspNetUserClaimsEntity userClaim = new AspNetUserClaimsEntity();
            userClaim.UserId = customerEntity.UserId.ToString();
            userClaim.ClaimValue = role;
            userClaim.ClaimType = "idr";
            _customerContext.Entry(userClaim).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(userClaim);

            AspNetUserClaimsEntity eUserClaim = new AspNetUserClaimsEntity();
            eUserClaim.UserId = customerEntity.UserId.ToString();
            eUserClaim.ClaimValue = encryptedemail;
            eUserClaim.ClaimType = "ecode";
            _customerContext.Entry(eUserClaim).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _customerContext.AspNetUserClaimsEntities.Add(eUserClaim);

        }
        public async Task<string?> RefferalLink(Guid id)
        {
            var ReferralLink = await _customerContext.CustomerEntities.Where(x => x.Id == id).Select(x => x.ReferralLink).FirstOrDefaultAsync();

            return ReferralLink;
        }

        public async Task<string?> Generateshortlink(Guid customerId)
        {
            try
            {
                var customer = await _customerContext.CustomerEntities
                    .Where(x => x.Id == customerId).FirstOrDefaultAsync();
                string longUrl;
                if (customer == null)
                    return null;

               longUrl = $"{CommonConnection.ShortLinkBaseURL}/signup?ref_id={customer.Reference}&ref_name={customer.FullName}";

                using HttpClient httpClient = new();

                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                      CommonConnection.TinyURL
                    );

                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                var payload = new
                {
                    url = longUrl,
                    domain = CommonConnection.TinyDomain
                };

                var content = new StringContent(
                    Newtonsoft.Json.JsonConvert.SerializeObject(payload),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await httpClient.PostAsync(
                    "https://api.tinyurl.com/create",
                    content
                );

                if (!response.IsSuccessStatusCode)
                    return null;

                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(responseJson);

                string shortUrl = result.data.tiny_url;

                customer.ReferralLink = shortUrl;
                _customerContext.CustomerEntities.Update(customer);
                 await _customerContext.SaveChangesAsync();

                return shortUrl;
            }
            catch (Exception)
            {
                throw; // ❌ never use throw ex
            }

        }

        #endregion mfa calls
    }

}