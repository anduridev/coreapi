
using Core.API.Modules.Security.ViewModels;
using Google.Authenticator;
using Kendo.Mvc.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.CardsModule.Security.Infra;
using NeoBankContainers.Services.Core.API.CardsModule.Security.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Context;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Security.Entities;
using NeoBankContainers.Services.Core.API.Modules.Security.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Infra;
using NeoBankContainers.Services.Core.API.Security.Context;
using NeoBankContainers.Services.Core.API.Security.Entities;
using Newtonsoft.Json;
using RestSharp;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using Twilio;
using Twilio.Rest.Verify.V2.Service;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using static Azure.Core.HttpHeader;
using ILogger = Serilog.ILogger;
using Method = RestSharp.Method;

namespace NeoBankContainers.Services.Core.API.CardsModule.Security.ApplicationService
{
    public class SecurityApplicationService : ISecurityApplicationService
    {
        private readonly SecurityQuestionsContext _securityQuestionsContext;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;

        public SecurityApplicationService(SecurityQuestionsContext securityQuestionsContext, ILogger logger, IConfiguration configuration)
        {
            _securityQuestionsContext = securityQuestionsContext;
            _logger = logger;
            _configuration = configuration;
        }

        #region Prasanna

        public string GetQRCodeText(string appName, string userEmail, string secretKey)
        {
            return $"otpauth://totp/{appName}:{userEmail}?secret={secretKey}&issuer={appName}";
        }

        public void ResetPassword(Guid customerId)
        {
            _logger.Information(SecurityLoggers.ResetPassword_Execution_Started_In_service, customerId);
            var customer = _securityQuestionsContext.customerEntities.Where(c => c.Id == customerId).FirstOrDefault();
            if (customer != null)
            {
                ResetPassword resetPassword = new ResetPassword();

                resetPassword.client_id = CommonConnection.Aut0_Client_id;
                resetPassword.connection = CommonConnection.Aut0_Connection;
                resetPassword.email = customer.Email;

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
                _logger.Information(SecurityLoggers.ResetPassword_Execution_Completed, customerId);
            }
            else
            {
                throw new DomainException(SecurityConstants.There_is_no_Account_Found);
            }
        }

        #endregion Prasanna

        #region Sai Kumar

        public Role RolePermissions(string appName)
        {
            _logger.Information(SecurityLoggers.GetRolePermissionsExecutionStarted, appName);
            Role roleSaveModel = new Role
            {
                Id = Guid.NewGuid(),
                RoleName = null,
                AppName = appName,
                CreatedBy = "System",
                CreatedDate = DateTime.UtcNow
            };

            roleSaveModel.features = (from rolepermission in _securityQuestionsContext.rolePermissionEntities.AsEnumerable().Where(x => string.Equals(x.AppName, appName, StringComparison.OrdinalIgnoreCase) && x.RoleId == null && x.Status == (int)RecordStatus.Active).AsQueryable()
                                      select new FeatureModel()
                                      {
                                          Id = rolepermission.Id,
                                          FeatureName = rolepermission.FeatureName,
                                          ScreenName = rolepermission.ScreenName,
                                          IsEnabled = rolepermission.IsEnabled,
                                          Permissionkey = rolepermission.Permissionkey,
                                          RecOrder = rolepermission.RecOrder,
                                          RecStatus = "Added",
                                          Permissions = rolepermission.Permissions != null ? JsonConvert.DeserializeObject<Permissions>(rolepermission.Permissions) : null,
                                      }).OrderBy(x => x.RecOrder).ToList();
            return roleSaveModel;
        }

        public async Task<FeatureModel?> AdminPermissions(Guid id)
        {
            _logger.Verbose(SecurityLoggers.AdminPermissionsStartedInService);
            _logger.Debug(SecurityLoggers.RetriveAdminPermissions);
            var features = await _securityQuestionsContext.rolePermissionEntities
                .Where(rp => rp.Id == id)
                .Select(rp => new FeatureModel
                {
                    Id = rp.Id,
                    FeatureName = rp.FeatureName,
                    ScreenName = rp.ScreenName,
                    IsEnabled = rp.IsEnabled,
                    Permissionkey = rp.Permissionkey,
                    RecOrder = rp.RecOrder,
                    Permissions = rp.Permissions != null ? JsonConvert.DeserializeObject<Permissions>(rp.Permissions) : null
                })
                .OrderBy(a => a.RecOrder)
                .FirstOrDefaultAsync();
            _logger.Information(SecurityLoggers.Admin_Permissions_Execution_Completed_In_Service);
            return features;
        }

        public async Task<IQueryable<RoleResponse>> GetRoles()
        {
            _logger.Verbose(SecurityLoggers.GetRolesExecutionStartedInService);
            _logger.Debug(SecurityLoggers.RetriveGetRoles);
            var roles = _securityQuestionsContext.roleEntities
        .Where(role => role.AppName == "Admin")
        .Select(role => new RoleResponse()
        {
            Id = role.Id,
            RoleName = role.Role,
            AppName = role.AppName,
            CreatedBy = role.CreatedBy,
            CreatedDate = role.CreatedDate,
            Status = GetRecordStatus(role.Status),
        })
                 .OrderByDescending(x => x.CreatedDate)
        .AsQueryable();
            _logger.Information(SecurityLoggers.Admin_Roles_Execution_Completed_In_Service);
            return roles;
        }

        public string RoleStatusUpdate(RoleStatus model, Guid roleId)
        {
            _logger.Information(SecurityLoggers.UserActiveInactiveObject, model);

            RoleStatusMethod(model, roleId);
            int statusnew = model.Status == SecurityConstants.Active ? 2 : 1;
            model.TableName = (model.TableName == "Security.UserRole") ? "Member.Customer" : model.TableName;

            var sql = $@"UPDATE {model.TableName} SET Status = @status, ModifiedBy = @modifiedBy, ModifiedDate = GETUTCDATE() WHERE Id = @id";

            _securityQuestionsContext.Database.ExecuteSqlRaw(
                sql,
                new SqlParameter("@status", statusnew),
                new SqlParameter("@modifiedBy", model.ModifiedBy),
                new SqlParameter("@id", roleId)
            );

            UpdateRoleInCustomer(model, roleId, statusnew);

            return "Successfully completed";
        }

        #endregion Sai Kumar

        public Task<List<AppsLu<Guid>>> GetApps()
        {
            List<AppsLu<Guid>> appsList = new List<AppsLu<Guid>>
                {
                    new AppsLu<Guid>
                    {
                        Id = Guid.Parse("BCD68999-39A6-4D62-BB6B-03E536E33E40"),
                        Name = "Admin"
                    }
                };
            return Task.FromResult(appsList);
        }

        public string EnableGoogleAuth(Guid customerId)
        {
            var customer = _securityQuestionsContext.customerEntities.Where(c => c.Id == customerId).FirstOrDefault();
            if (customer != null)
            {
                string secretKey = GenerateRandomKey();
                customer.SecretKey = secretKey;

                if (customer.Email != null)
                {
                    var secretText = GetQRCodeText(CommonConnection.AppName, customer.Email, secretKey);
                    _securityQuestionsContext.customerEntities.Update(customer);
                    _securityQuestionsContext.SaveChanges();

                    return secretText;
                }
            }
            throw new DomainException(SecurityConstants.There_is_no_Customer_With_this_Id);
        }

        public bool VerifyGoogleCode(Guid customerId, Verify verify)
        {
            var customer = _securityQuestionsContext.customerEntities.Where(c => c.Id == customerId).FirstOrDefault();
            if (customer != null && !string.IsNullOrEmpty(customer.SecretKey))
            {
                return ValidateTwoFactorPIN(customer.SecretKey, verify);
            }
            return false;
        }

        public async Task<string> PhoneVerification(Guid customerId, string? code)
        {
            _logger.Verbose(SecurityLoggers.PhoneVerificationExecutionStartedInService);
            _logger.Debug(SecurityLoggers.ValidatePhoneVerification);
            var customer = await _securityQuestionsContext.customerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            if (customer == null)
                return "Invalid Code";

            var user = await _securityQuestionsContext.AspNetUsers.FirstOrDefaultAsync(x => x.Id == customer.UserId.ToString());

            if (CommonConnection.Env == "DEV" || CommonConnection.Env == "TST")
                await ConfirmUserPhone(user);
            if (CommonConnection.Env == "PRD" || CommonConnection.Env == "STG")
            {
                return await HandlePrdPhoneVerification(code, customer, user);
            }

            _logger.Information(SecurityLoggers.PhoneVerificationExecutionCompletedInService);
            return "Approved";
        }

        private async Task<string> HandlePrdPhoneVerification(string? code, CustomerEntity customer, AspNetUsers? user)
        {
            _logger.Information("OTP verification started");

            string? encryptedCode = string.IsNullOrEmpty(code) ? null : AesEncryptDecrypt.DecryptString(code);
            string phoneNumber = customer.PhoneCode + customer.PhoneNo;

            if (string.IsNullOrEmpty(phoneNumber))
                return "Invalid Code";

            TwilioClient.Init(CommonConnection.AccountSid, CommonConnection.AuthToken);
            try
            {
                var verification = VerificationCheckResource.Create(to: phoneNumber, code: encryptedCode, pathServiceSid: CommonConnection.ServiceId);

                if (verification == null || !string.Equals(verification.Status, "Approved", StringComparison.OrdinalIgnoreCase))
                    throw new DomainException("Invalid code");

                await ConfirmUserPhone(user);
                return verification.Status;
            }
            catch (Twilio.Exceptions.ApiException ex)
            {

                if (ex.Code == 20404)
                {
                    throw new DomainException("No active verification found for this number. Resend a one-time code to continue.");
                }

                _logger.Error(ex, "Verify check failed. Code={Code}, Info={MoreInfo}", ex.Code, ex.MoreInfo);
                throw;
            }
        }



        private async Task ConfirmUserPhone(AspNetUsers? user)
        {
            if (user != null)
            {
                user.PhoneNumberConfirmed = true;
                _securityQuestionsContext.AspNetUsers.Update(user);
                await _securityQuestionsContext.SaveChangesAsync();
            }
        }

        public async Task<bool> SendOTP(Guid customerId, bool isResendOTP)
        {
            _logger.Verbose(SecurityLoggers.SendOTPExecutionStartedInService);
            _logger.Debug(SecurityLoggers.ValidateSendOTP);

            if (CommonConnection.Env == "DEV" || CommonConnection.Env == "TST")
                return true;

            if (CommonConnection.Env == "PRD" || CommonConnection.Env == "STG")
            {
                string accountSid = CommonConnection.AccountSid;
                string authToken = CommonConnection.AuthToken;
                string serviceId = CommonConnection.ServiceId;
                _logger.Information("Enter into OTP sending");
                TwilioClient.Init(accountSid, authToken);
                var customerData = await _securityQuestionsContext.customerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
                if (customerData != null)
                {
                    string phoneNo = customerData.PhoneCode + "" + customerData.PhoneNo;
                    if (phoneNo != null && phoneNo != string.Empty)
                    {
                        if (isResendOTP)
                        {
                            _logger.Information("Enter into ResetOTP");
                            ResetOTP(serviceId, phoneNo);
                            _logger.Information("Reset OTP Completed");
                        }
                        VerificationResource.Create(to: phoneNo, channel: "sms", pathServiceSid: serviceId);
                        _logger.Information("sucessfully sended");
                    }
                }
                return true;
            }
            return false;
        }

        public async Task<bool> SendEmailOtp(Guid customerId)
        {
            try
            {
                if (CommonConnection.Env == "DEV" || CommonConnection.Env == "TST")
                    return true;

                if (CommonConnection.Env == WalletConstant.PRD || CommonConnection.Env == "STG")
                {
                    string memberemail = await _securityQuestionsContext.customerEntities.Where(a => a.Id == customerId).Select(a => a.Email).FirstOrDefaultAsync();
                    if (!string.IsNullOrEmpty(memberemail))
                    {
                        TwilioClient.Init(CommonConnection.SendGridAccountSId, CommonConnection.SendGridAuthToken);

                        Dictionary<string, object> channelConfiguration = new Dictionary<string, object>() { { "template_id", CommonConnection.SendGridTemplateId }, { "from", CommonConnection.SendGridFromEmail }, { "from_name", CommonConnection.SendGridFromUserName } };
                        VerificationResource verification = VerificationResource.Create(
                        channelConfiguration: channelConfiguration,
                        to: memberemail,
                        channel: "email",
                        pathServiceSid: CommonConnection.TwillioServiceId
                        );
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.Error($"exception occured {ex.Message}");
                throw new DomainException("Please try after some time");
            }
        }

        public async Task<string> VerifyEmailOtp(Guid customerId, string code)
        {
            try
            {
                if (CommonConnection.Env == "DEV" || CommonConnection.Env == "TST")
                    return "Approved";
                if (CommonConnection.Env == "PRD" || CommonConnection.Env == "STG")
                {
                    code = (!string.IsNullOrEmpty(code)) ? AesEncryptDecrypt.DecryptString(code) : string.Empty;
                    string accountSid = CommonConnection.SendGridAccountSId;
                    string authToken = CommonConnection.SendGridAuthToken;
                    string serviceId = CommonConnection.TwillioServiceId;
                    _logger.Information("Email OTP verification started");
                    TwilioClient.Init(accountSid, authToken);
                    string? email = await _securityQuestionsContext.customerEntities.Where(a => a.Id == customerId).Select(a => a.Email).FirstOrDefaultAsync();
                    VerificationCheckResource? verification = null;
                    if (!string.IsNullOrEmpty(email))
                    {
                        verification = VerificationCheckResource.Create(to: email, code: code.ToString(), pathServiceSid: serviceId);

                        if (verification == null || verification.Status.ToLower() != "Approved".ToLower())
                        {
                            throw new DomainException("Invalid Code");
                        }

                        return verification.Status;
                    }
                    _logger.Information("Email OTP Verification Sucess");

                    return "Invalid Code";
                }

                return "Approved";

            }
            catch (Exception ex)
            {
                _logger.Error("400 status code " + ex.Message);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        public void ResetOTP(string serviceId, string phoneno)
        {
            VerificationResource.Update(
       status: VerificationResource.StatusEnum.Canceled,
       pathServiceSid: serviceId,
       pathSid: phoneno);
        }

        public async Task<SecurityChanges> GetVerificationFields(Guid customerId)
        {
            _logger.Information(LoggerMessages.SecurityApplicationServiceGetVerificationFieldsMethodExecutionStarted, customerId);
            var customerSecurity = await _securityQuestionsContext.CustomerSecurityEntities.Where(cs => cs.CustomerId == customerId).ToListAsync();

            if (customerSecurity == null || customerSecurity.Count == 0)
            {
                throw new DomainException(LoggerMessages.Customersecuritydatanotfound);
            }

            SecurityChanges securityChanges = new SecurityChanges();

            foreach (var data in customerSecurity)
            {
                switch (data.SecurityType)
                {
                    case SecurityConstants.EmailVerification:
                        securityChanges.IsEmailVerification = data.IsEnable;
                        break;

                    case SecurityConstants.PhoneVerification:
                        securityChanges.IsPhoneVerified = data.IsEnable;
                        break;

                    case SecurityConstants.LiveVerification:
                        securityChanges.IsLiveVerification = data.IsEnable;
                        break;

                    case SecurityConstants.TwoFactorVerification:
                        securityChanges.IsTwoFactorEnabled = data.IsEnable;
                        break;

                    default:
                        throw new DomainException(LoggerMessages.Invalidsecurityaspect);
                }
            }
            securityChanges.IsMfaEnabled = await TwoFactorVerficationAuthentication(customerId);

            _logger.Information(LoggerMessages.SecurityApplicationServiceGetVerificationFieldsMethodExecutioncompleted, customerId);
            return securityChanges;
        }
        public async Task<bool> TwoFactorVerficationAuthentication(Guid customerId)
        {
            var customerData = await _securityQuestionsContext.customerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customerData == null)
                throw new DomainException("Customer was not found");

            string formattedUserId = "auth0|" + customerData.UserId.ToString();
            RestResponse responsetoken = GetAuth0Tokens();
            AuthoBarrerToken token = JsonConvert.DeserializeObject<AuthoBarrerToken>(responsetoken.Content);
            if (string.IsNullOrEmpty(token.access_token))
                throw new Exception("Failed to retrieve Auth0 token.");

            var client = new RestClient($"{CommonConnection.Authority}api/v2/users/" + formattedUserId + "/authentication-methods");
            var request = new RestRequest();
            request.Method = Method.Get;
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", "Bearer " + token.access_token);
            request.AddHeader("Content-Type", "application/json");
            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                List<Customer2faCodeVerfication> auth0CustomersData = JsonConvert.DeserializeObject<List<Customer2faCodeVerfication>>(response.Content);
                Customer2faCodeVerfication customer2FaCodeVerfication = auth0CustomersData.FirstOrDefault(a => a.type.ToLower() == "totp");

                if (customer2FaCodeVerfication != null && customer2FaCodeVerfication?.confirmed == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public async Task<string> UpdateSecurity(SecurityChanges securityChanges, Guid customerId, string type)
        {
            var dataList = await _securityQuestionsContext.CustomerSecurityEntities.Where(x => x.CustomerId == customerId).ToListAsync();

            if (dataList == null || dataList.Count == 0)
            {
                throw new DomainException(LoggerMessages.Customersecuritydatanotfound);
            }

            if (type == "verifications")
            {
                foreach (var data in dataList)
                {
                    switch (data.SecurityType)
                    {
                        case SecurityConstants.EmailVerification:
                            data.IsEnable = securityChanges.IsEmailVerification;
                            break;

                        case SecurityConstants.PhoneVerification:
                            data.IsEnable = securityChanges.IsPhoneVerified;
                            break;

                        case SecurityConstants.LiveVerification:
                            data.IsEnable = securityChanges.IsLiveVerification;
                            break;

                        case SecurityConstants.TwoFactorVerification:

                            data.IsEnable = securityChanges.IsTwoFactorEnabled;
                            break;

                        default:
                            throw new DomainException(LoggerMessages.Invalidsecurityaspect);
                    }
                    _securityQuestionsContext.CustomerSecurityEntities.Update(data);
                }
                await _securityQuestionsContext.SaveChangesAsync();
            }
            if (type == "2fa" && securityChanges != null && securityChanges.IsMfaEnabled != null)
            {
                var customerData = await _securityQuestionsContext.customerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
                if (customerData == null)
                {
                    throw new DomainException("Customer was not found");
                }

                string formattedUserId = "auth0|" + customerData.UserId.ToString();

                RestResponse responsetoken = GetAuth0Tokens();

                AuthoBarrerToken token = JsonConvert.DeserializeObject<AuthoBarrerToken>(responsetoken.Content);

                if (securityChanges.IsMfaEnabled == true)
                {
                    var jsonBody = new
                    {
                        user_id = formattedUserId,
                        email = customerData.Email,
                        send_mail = true,
                        email_locale = customerData.Email
                    };


                    if (string.IsNullOrEmpty(token.access_token))
                    {
                        throw new Exception("Failed to retrieve Auth0 token.");
                    }
                    string output1 = JsonConvert.SerializeObject(jsonBody);
                    var client = new RestClient(CommonConnection.Authority + "api/v2/guardian/enrollments/ticket");
                    var request = new RestRequest();
                    request.Method = Method.Post;
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Authorization", "Bearer " + token.access_token);
                    request.AddHeader("Content-Type", "application/json");
                    request.AddParameter("application/json", output1, ParameterType.RequestBody);
                    var response = await client.ExecuteAsync(request);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        Customer2faTicketsemail customer2FaTicketsemail = JsonConvert.DeserializeObject<Customer2faTicketsemail>(response.Content);
                        return customer2FaTicketsemail.ticket_url;
                    }
                    else
                    {
                        return "Something went wrong. Please try again later";
                    }

                }
                else if (securityChanges.IsMfaEnabled == false)
                {
                    var rclient = new RestClient($"{CommonConnection.Authority}api/v2/users/" + formattedUserId + "/enrollments");
                    var rrequest = new RestRequest();
                    rrequest.Method = Method.Get;
                    rrequest.AddHeader("Accept", "application/json");
                    rrequest.AddHeader("Authorization", "Bearer " + token.access_token);
                    rrequest.AddHeader("Content-Type", "application/json");
                    var responses = await rclient.ExecuteAsync(rrequest);
                    if (responses.StatusCode == HttpStatusCode.OK)
                    {
                        List<CustomertwoFaReponse> customer2FaTicketsemail = JsonConvert.DeserializeObject<List<CustomertwoFaReponse>>(responses.Content);
                        var customer2FADATA = customer2FaTicketsemail.FirstOrDefault(a => a.status.ToLower() == "confirmed" && a.type.ToLower() == "authenticator");
                        if (customer2FADATA != null)
                        {
                            var client = new RestClient(CommonConnection.Authority + "api/v2/guardian/enrollments/" + customer2FADATA.id + "");
                            var request = new RestRequest();
                            request.Method = Method.Delete;
                            request.AddHeader("Accept", "application/json");
                            request.AddHeader("Authorization", "Bearer " + token.access_token);
                            request.AddHeader("Content-Type", "application/json");
                            var response = await client.ExecuteAsync(request);
                            if (response.StatusCode == HttpStatusCode.NoContent)
                            {
                                return "Success";
                            }
                            else
                            {
                                return "Failed";
                            }
                        }
                    }
                    else
                    {
                        return "Please enable Two-Factor Authentication first";
                    }
                }
                return "Failed";
            }

            return SecurityConstants.SecurityChangesUpdatedSucessFully;
        }

        #region AdminRevamp

        public async Task<List<MenuLinksViewModel>> MenuLinks(Guid customerId)
        {
            _logger.Information(SecurityLoggers.MenuLinks_Execution_Started_In_service, customerId);
            var customer = await _securityQuestionsContext.customerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customer != null && customer.RoleId != Guid.Empty)
            {
                var accountType = customer.AccountType?.ToLower() ?? string.Empty;
                var menuLinksViewModel = (from roles in _securityQuestionsContext.rolePermissionEntities.OrderBy(x => x.RecOrder).AsQueryable()
                                          where roles.RoleId == customer.RoleId
                                          && roles.IsEnabled
                                          && ((!string.Equals(accountType, "personal", StringComparison.OrdinalIgnoreCase) && !string.Equals(accountType, "employee", StringComparison.OrdinalIgnoreCase)) || roles.FeatureName != "Team")
                                          select new MenuLinksViewModel()
                                          {
                                              Id = roles.Id,
                                              FeatureName = roles.FeatureName,
                                              ScreenName = roles.ScreenName,
                                              Permissionkey = roles.Permissionkey,
                                              IsEnabled = roles.IsEnabled,
                                              ClassName = roles.ClassName,
                                              Icon = string.Empty,
                                              Path = roles.Path,
                                              ParentId = roles.ParentId,
                                              IsAnalytics = roles.IsAnalytics,
                                              IsHelpLink = roles.IsEnableHelpLink,
                                              HelpLink = roles.HelpLinkURL
                                          }).AsQueryable();
                if (customer.PooledAccount?.ToLower() == "enabled" && CommonConnection.IsDynamicBank)
                {
                    menuLinksViewModel = menuLinksViewModel.Where(x => x.FeatureName != null && x.FeatureName.ToLower() != "banks").AsQueryable();
                }
                _logger.Information(SecurityLoggers.MenuLinks_Execution_Completed_In_service, customerId);
                return await menuLinksViewModel.ToListAsync();
            }
            else
            {
                _logger.Warning("No RoleId found for CustomerId: {customerId}", customerId);
                return new List<MenuLinksViewModel>();
            }
        }

        public async Task<GridMetaDataViewModel> GetGridMetaData(string screenName, Guid customerId)
        {
            _logger.Information(SecurityLoggers.GridMetaData_Execution_Started_In_Security_Application_service);
            var gridMetaData = await _securityQuestionsContext.GridMetaDataEntities.Where(a => a.ScreenName != null && screenName != null && a.ScreenName.ToLower() == screenName.ToLower() && a.UserId == customerId).FirstOrDefaultAsync();
            if (gridMetaData == null)
            {
                gridMetaData = _securityQuestionsContext.GridMetaDataEntities.Where(x => x.UserId == Guid.Empty && x.ScreenName == screenName).FirstOrDefault();
            }
            return gridMetaData == null ? new GridMetaDataViewModel() : new GridMetaDataViewModel
            {
                Id = gridMetaData.Id,
                UserId = gridMetaData.UserId,
                ScreenName = gridMetaData.ScreenName,
                GridMetaData = gridMetaData.GridMetaData
            };
        }

        public async Task<MetadataVM> SaveLayout(MetadataVM model)
        {
            _logger.Information(LoggerMessages.SaveGridMetaData_Execution_Started_In_SecurityApplicationservice);
            var gridmetadata = await _securityQuestionsContext.GridMetaDataEntities.Where(x => x.UserId == model.UserId && x.ScreenName == model.ScreenName).FirstOrDefaultAsync();
            if (gridmetadata == null)
            {
                GridMetaDataEntity metaDataEntity = new GridMetaDataEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = model.UserId,
                    ScreenName = model.ScreenName,
                    Status = model.Status,
                    CreatedBy = "System",
                    GridMetaData = model.GridMetaData
                };
                _securityQuestionsContext.Add(metaDataEntity);
            }
            else
            {
                gridmetadata.UserId = model.UserId;
                gridmetadata.ScreenName = model.ScreenName;
                gridmetadata.Status = model.Status;
                gridmetadata.GridMetaData = model.GridMetaData;
                _securityQuestionsContext.Update(gridmetadata);
            }
            _securityQuestionsContext.SaveChanges();
            _logger.Information(LoggerMessages.SaveGridMetaData_Execution_Completed_In_SecurityApplicationservice);
            return model;
        }

        public async Task<bool> ResetLayOut(string screenName, Guid userId)
        {
            _logger.Information(SecurityLoggers.Delete_GridMetaData_Execution_Started_In_SecurityApplicationservice);
            var gridmetadata = await _securityQuestionsContext.GridMetaDataEntities.Where(x => x.ScreenName == screenName && x.UserId == userId).FirstOrDefaultAsync();
            if (gridmetadata != null)
            {
                _securityQuestionsContext.Remove(gridmetadata);
                _securityQuestionsContext.SaveChanges();
                return true;
            }
            _logger.Information(LoggerMessages.DeleteGridMetadataExecutionCompleted);
            return false;
        }

        #endregion AdminRevamp

        #region Private methods
        private static RestResponse GetAuth0Tokens()
        {
            var auth0TokenGeneration = new Auth0TokenGeneration
            {
                client_id = CommonConnection.Aut0_token_Client_id,
                client_secret = CommonConnection.Aut0_token_client_secret,
                audience = CommonConnection.Authority + "api/v2/",
                grant_type = CommonConnection.Aut0_grant_type
            };

            string output = JsonConvert.SerializeObject(auth0TokenGeneration);

            var options = new RestClientOptions(CommonConnection.Authority + "oauth/token");
            var client = new RestClient(options);

            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(output, DataFormat.Json);

            RestResponse response = client.Execute(request);
            return response;
        }

        private static long GetCurrentTimeStep()
        {
            // The time step for TOTP is typically 30 seconds
            const int timeStep = 30;
            // Get the current time in seconds since the Unix epoch
            long currentTimeSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            // Calculate the time step by dividing the current time by the time step interval
            return currentTimeSeconds / timeStep;
        }

        private static bool ValidateTwoFactorPIN(string secretKey, Verify verify)
        {
            verify.Code = verify.Code != null ? AesEncryptDecrypt.DecryptString(verify.Code) : null;
            byte[] secretKeyBytes = Base32Encoding.ToBytes(secretKey);
            long timeStepMatched = GetCurrentTimeStep();

            for (int i = -1; i <= 1; i++)
            {
                long timeStep = timeStepMatched + i;
                byte[] challenge = BitConverter.GetBytes(timeStep);
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(challenge);

#pragma warning disable S4790 // Suppress weak hash algorithm warning
                using (var hmac = new HMACSHA1(secretKeyBytes)) // HMACSHA1 is required for Google Authenticator
#pragma warning restore S4790
                {
                    byte[] hash = hmac.ComputeHash(challenge);
                    int offset = hash[hash.Length - 1] & 0x0F;
                    int binaryCode = ((hash[offset] & 0x7f) << 24) |
                                     ((hash[offset + 1] & 0xff) << 16) |
                                     ((hash[offset + 2] & 0xff) << 8) |
                                     (hash[offset + 3] & 0xff);
                    int validationCode = binaryCode % 1000000;

                    if (validationCode.ToString("D6") == verify.Code)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        private void RoleStatusMethod(RoleStatus model, Guid roleId)
        {
            if (model.TableName == "Security.Role")
            {
                var data = _securityQuestionsContext.roleEntities.Where(x => x.Id == roleId).FirstOrDefault();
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
                _securityQuestionsContext.Database.ExecuteSqlRaw(@"UPDATE asp SET asp.LockoutEnabled = @lockoutEnabled, ModifiedDate = GetDate()
                                                                    FROM Member.Customer mm
                                                                    JOIN AspNetUsers asp ON mm.UserId = asp.Id
                                                                    WHERE mm.Id = @customerId",
                                                                    new SqlParameter("@lockoutEnabled", statusnew == 2 ? 0 : statusnew),
                                                                    new SqlParameter("@customerId", id)
                );
            }
            else if (model.TableName == "Security.Role")
            {
                _securityQuestionsContext.Database.ExecuteSqlRaw(@"UPDATE asp SET asp.LockoutEnabled = @lockoutEnabled, ModifiedDate = GetDate()
                                                                      FROM Member.Customer mm
                                                                      JOIN AspNetUsers asp ON mm.UserId = asp.Id
                                                                      JOIN Security.UserRole cu ON cu.CustomerId = mm.Id
                                                                      WHERE cu.Id = @userRoleId",
                                                                      new SqlParameter("@lockoutEnabled", statusnew == 2 ? 0 : statusnew),
                                                                      new SqlParameter("@userRoleId", id)
                );
            }
        }

        private static RecordStatus GetRecordStatus(int status)
        {
            if (status == 1)
            {
                return RecordStatus.Active;
            }
            else if (status == 2)
            {
                return RecordStatus.Inactive;
            }
            else
            {
                return RecordStatus.Disable;
            }
        }

        private static string GenerateRandomKey()
        {
            byte[] buffer = new byte[10];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buffer);
            }
            return Base32Encoding.ToString(buffer);
        }

        public async Task<Role> GetRolePermission(Guid id)
        {
            var role = await _securityQuestionsContext.roleEntities.FirstOrDefaultAsync(x => x.Id == id);

            if (role != null)
            {
                var roleSaveModel = new Role
                {
                    Id = role.Id,
                    RoleName = role.Role,
                    AppId = role.AppId,
                    AppName = role.AppName,
                    CreatedBy = role.CreatedBy,
                    ModifiedBy = role.ModifiedBy,
                    CreatedDate = role.CreatedDate,
                    ModifiedDate = role.ModifiedDate
                };
                var features = await _securityQuestionsContext.rolePermissionEntities
                    .Where(rp => rp.RoleId == role.Id && rp.IsEnabled)
                    .Select(rp => new FeatureModel
                    {
                        Id = rp.Id,
                        FeatureName = rp.FeatureName,
                        ScreenName = rp.ScreenName,
                        IsEnabled = rp.IsEnabled,
                        Permissionkey = rp.Permissionkey,
                        RecOrder = rp.RecOrder,
                        Permissions = rp.Permissions != null ? JsonConvert.DeserializeObject<Permissions>(rp.Permissions) : null
                    }).OrderBy(a => a.RecOrder).ToListAsync();
                roleSaveModel.features = features;
                return roleSaveModel;
            }
            else
            {
                throw new DomainException(SecurityConstants.Role_does_not_exists);
            }
        }

        #endregion Private methods


        public async Task<string> RoleSave(RoleSaveModel roleSaveModel)
        {
            try
            {
                Modelvalidations(roleSaveModel.RoleName, roleSaveModel.AppName, roleSaveModel.Id);
                var allRoles = _securityQuestionsContext.rolePermissionEntities.AsQueryable();
                var defaultRoles = allRoles.Where(x => x.RoleId == null).AsQueryable();
                var roles = await _securityQuestionsContext.roleEntities.Where(x => x.Id == roleSaveModel.Id).FirstOrDefaultAsync();
                List<ParentIdsModel> parentIds = new List<ParentIdsModel>();
                if (roles != null)
                {
                    UpdateRole(roleSaveModel, roles);
                    //List<RolePermissionEntity> rolepermissions = _securityQuestionsContext.rolePermissionEntities.Where(x => x.RoleId == roles.Id).ToList();
                    List<RolePermissionEntity> rolepermissions = allRoles.Where(x => x.RoleId == roles.Id).ToList();
                    foreach (var feature in roleSaveModel.features)
                    {
                        if (feature.Permissions != null)
                        {
                            if (feature.RecStatus == "Modified" || feature.RecStatus == null)
                            {
                                UpdateRolePermissions(roleSaveModel, rolepermissions, feature, defaultRoles, parentIds);
                            }
                            else if (feature.RecStatus == "Added")
                            {
                                InsertRolePermission(roleSaveModel, roles, feature, defaultRoles, parentIds);
                            }
                        }
                    }
                }
                else
                {
                    var newRole = new RoleEntity
                    {
                        Id = Guid.NewGuid(),
                        AppName = roleSaveModel.AppName != null ? roleSaveModel.AppName : null,
                        Role = roleSaveModel.RoleName,
                        CreatedBy = roleSaveModel.CreatedBy,
                        Status = (int)RecordStatus.Active,
                        CreatedDate = DateTime.Now,
                    };
                    _securityQuestionsContext.roleEntities.Add(newRole);
                    foreach (var feature in roleSaveModel.features)
                    {
                        try
                        {
                            InsertRolePermission(roleSaveModel, newRole, feature, defaultRoles, parentIds);
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }
                }
                try
                {
                    _securityQuestionsContext.SaveChanges();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
                return "Role saved successfully";
            }
            catch (DomainException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.Security };
                _logger.Error(SecurityConstants.ErrorMessage, ex, additinalproperties);
                throw new DomainException(ex.Message);
            }
            catch (ExchangeSystemException ex)
            {
                var additinalproperties = new { ErrorCode = ErrorCode.Security };
                _logger.Error(SecurityLoggers.ErrorOccurredInAdminApps, ex, additinalproperties);
                throw new ExchangeSystemException(ex.Message);
            }
        }

        private void Modelvalidations(string roleName, string appName, Guid roleId)
        {
            RoleEntity existrole = _securityQuestionsContext.roleEntities.Where(x => x.Role == roleName && x.Id != roleId && x.AppName == appName).FirstOrDefault();
            if (existrole != null)
            {
                throw new DomainException(SecurityConstants.Role_Name_is_already_exist);
            }
        }

        private void UpdateRole(RoleSaveModel roleSaveModel, RoleEntity roles)
        {
            roles.Role = roleSaveModel.RoleName;
            roles.ModifiedBy = roleSaveModel.ModifiedBy;
            roles.ModifiedDate = DateTime.Now;
            _securityQuestionsContext.roleEntities.Update(roles);
        }
        private void InsertRolePermission(RoleSaveModel roleSaveModel, RoleEntity newRole, FeaturesModel feature, IQueryable<RolePermissionEntity> rolePermissions, List<ParentIdsModel> parentIds)
        {
            var parentId = parentIds.Where(x => x.FeatureName.ToLower() == feature.FeatureName.ToLower()).Select(x => x.Id).FirstOrDefault();
            var newRolePermission = new RolePermissionEntity
            {
                Id = Guid.NewGuid(),
                RoleId = newRole.Id,
                AppName = roleSaveModel.AppName,
                FeatureName = feature.FeatureName,
                ScreenName = feature.ScreenName,
                IsEnabled = feature.IsEnabled,
                CreatedBy = newRole.CreatedBy,
                CreatedDate = DateTime.Now,
                Status = (int)RecordStatus.Active,
                Permissionkey = feature.Permissionkey,
                RecOrder = feature.RecOrder++,
                Permissions = JsonConvert.SerializeObject(feature.Permissions),
                IsAnalytics = roleSaveModel.IsAnalytics,
                Path = rolePermissions.Where(x => x.ScreenName.ToLower() == feature.ScreenName.ToLower() && x.FeatureName.ToLower() == feature.FeatureName.ToLower() && x.Permissionkey.ToLower() == feature.Permissionkey.ToLower() && x.Status == (int)RecordStatus.Active).Select(x => x.Path).FirstOrDefault(),
                ClassName = rolePermissions.Where(x => x.ScreenName.ToLower() == feature.ScreenName.ToLower() && x.FeatureName.ToLower() == feature.FeatureName.ToLower() && x.Permissionkey.ToLower() == feature.Permissionkey.ToLower() && x.Status == (int)RecordStatus.Active).Select(x => x.ClassName).FirstOrDefault(),
                ParentId = parentId != Guid.Empty ? parentId : null
            };
            ParentIdsModel parentIdsModel = new ParentIdsModel()
            {
                Id = newRolePermission.Id,
                FeatureName = newRolePermission.FeatureName,
            };
            parentIds.Add(parentIdsModel);
            _securityQuestionsContext.rolePermissionEntities.Add(newRolePermission);
        }

        private void UpdateRolePermissions(RoleSaveModel roleSaveModel, List<RolePermissionEntity> rolepermissions, FeaturesModel feature, IQueryable<RolePermissionEntity> rolePermissions, List<ParentIdsModel> parentIds)
        {
            RolePermissionEntity rolePermission = rolepermissions.FirstOrDefault(x => x.Id == feature.Id);
            rolePermission.Permissions = feature.Permissions != null ? JsonConvert.SerializeObject(feature.Permissions) : null;
            var viewAction = feature.Permissions.Actions.FirstOrDefault(action => action.Name == "View");
            rolePermission.IsEnabled = viewAction?.IsEnabled ?? false;
            rolePermission.ModifiedBy = roleSaveModel.ModifiedBy;
            rolePermission.ModifiedDate = DateTime.UtcNow;
            //rolePermission.IsAnalytics = roleSaveModel.IsAnalytics;
            //rolePermission.Path = rolePermissions.Where(x => x.ScreenName.ToLower() == feature.ScreenName.ToLower() && x.FeatureName.ToLower() == feature.FeatureName.ToLower() && x.Permissionkey.ToLower() == feature.Permissionkey.ToLower() && x.Status == (int)RecordStatus.Active).Select(x => x.Path).FirstOrDefault();
            //rolePermission.ClassName = rolePermissions.Where(x => x.ScreenName.ToLower() == feature.ScreenName.ToLower() && x.FeatureName.ToLower() == feature.FeatureName.ToLower() && x.Permissionkey.ToLower() == feature.Permissionkey.ToLower() && x.Status == (int)RecordStatus.Active).Select(x => x.ClassName).FirstOrDefault();
            //rolePermission.ParentId = parentIds.Where(x => x.FeatureName.ToLower() == feature.FeatureName.ToLower()).Select(x => x.Id).FirstOrDefault();
            _securityQuestionsContext.rolePermissionEntities.Update(rolePermission);
            ParentIdsModel parentIdsModel = new ParentIdsModel()
            {
                Id = rolePermission.Id,
                FeatureName = rolePermission.FeatureName,
            };
            parentIds.Add(parentIdsModel);
        }

        public async Task<string> PhVerification(Guid customerId, string? code)
        {
            _logger.Verbose(SecurityLoggers.PhoneVerificationExecutionStartedInService);
            _logger.Debug(SecurityLoggers.ValidatePhoneVerification);
            var customer = await _securityQuestionsContext.customerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            if (customer == null)
                return "Invalid Code";

            var user = await _securityQuestionsContext.AspNetUsers.FirstOrDefaultAsync(x => x.Id == customer.UserId.ToString());

            if (CommonConnection.Env == "DEV" || CommonConnection.Env == "TST")
                await ConfirmUserPhone(user);
            if (CommonConnection.Env == "PRD" || CommonConnection.Env == "STG")
            {
                await HandlePrdPhoneVerification(code, customer, user);
            }

            await PhoneVerificationValutCreation(customer);

            _logger.Information(SecurityLoggers.PhoneVerificationExecutionCompletedInService);
            return "Approved";
        }

        private async Task PhoneVerificationValutCreation(CustomerEntity customer)
        {
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == CommonConstants.RegistrationProcess).Select(c => c.ValueorJson).FirstOrDefault();
            var result = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
            if (result.IsInitialVaultRequired == true)
            {
                _logger.Information("pooled account status was updated");
                customer.PooledAccount = CommonConnection.PooledAccount;
                _securityQuestionsContext.customerEntities.Update(customer);
                await _securityQuestionsContext.SaveChangesAsync();
            }
            if (result.IsPhNoApprovalRequired == true)
            {

                _logger.Information("Before SB condition check");
                _logger.Information(JsonConvert.SerializeObject(result));
                _logger.Information($"Customer: {customer.Id}, State={customer.State}, Vault={customer.VaultAccountId}");

                if ((result != null && result.IsApprovalRequireWhileSignup == false && result.IsInitialVaultRequired == true && result.IsPhNoApprovalRequired == true) && customer != null && customer.State.ToLower() == "approved" && string.IsNullOrEmpty(customer.VaultAccountId) && customer.AccountType.ToLower() != CommonConstants.Employee.ToLower())
                {
                    _logger.Information("phone verifitcaion time service bus calling");
                    Verification verification = new Verification();
                    verification.CustomerId = customer.Id;
                    verification.IsRegister = true;
                    SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("KycVerification:ServiceBusPublisher").Value, _configuration.GetSection("KycVerification:ServiceBusTopic").Value);
                    await sender.SendMessage(verification, customer.Id.ToString().ToUpper() + "OPVERIFICATION");
                    _logger.Information("phone verifitcaion time service bus completed");
                }
            }
        }
    }
}