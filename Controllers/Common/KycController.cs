using Azure.Messaging.ServiceBus;
using Core.API.Modules.Common.ViewModel;
using Core.API.Modules.Kyc.ViewModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Kyc.AppilicationService;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Context;
using NeoBankContainers.Services.Core.API.Modules.Kyc.Infra;
using NeoBankContainers.Services.Core.API.Modules.Kyc.ViewModel;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Twilio.TwiML.Voice;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class KycController : ControllerBase
    {

        private readonly IKycAppilicationService _kycAppilicationService;
        private readonly ILogger _logger;
        private static readonly string SUMSUB_SECRET_KEY = CommonConnection.SUMSUB_SECRET_KEY;
        private static readonly string SUMSUB_APP_TOKEN = CommonConnection.SUMSUB_APP_TOKEN;
        private static readonly string SUMSUB_TEST_BASE_URL = CommonConnection.SUMSUB_TEST_BASE_URL;
        private readonly IConfiguration _configuration;
        private readonly KycContext _kycContext;

        public KycController(IKycAppilicationService kycAppilicationServicec, ILogger logger, IConfiguration configuration, KycContext kycContext)
        {
            _kycAppilicationService = kycAppilicationServicec;
            _logger = logger;
            _configuration = configuration;
            _kycContext = kycContext;
        }

        #region Used

        #region KYC

        [HttpGet("v1/kyc")]
        [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> KycDetails()
        {
            _logger.Verbose(LoggerMessages.KycDetails_Execution_Started);

            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _kycAppilicationService.KycDetails(customerId);

            return Ok(result);
        }


        [HttpGet("v1/kyc/kycexempt")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public IActionResult KYCExempt()
        {
            var excempt = new
            {
                Step1 = "",
                Step2 = "",
                Step3 = "",
            };

            return Ok(excempt);
        }

        [HttpPost("v1/kyc")]
        [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> CustomerKyc(KycDetails kyc)
        {

            _logger.Verbose(LoggerMessages.SaveKyc_Execution_Started, kyc);
            _logger.Debug(LoggerMessages.Validating_SaveKyc, kyc);

            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKyc_Received, ModelState);
                return BadRequest(ModelState);
            }

            _logger.Information(LoggerMessages.SaveKyc_Execution_Started, kyc);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;

            return Ok(await _kycAppilicationService.SaveKYC(kyc, customerId));
        }

        [HttpPut("v1/kyc")]
        [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> UpdateKycDetails(KycDetails kyc)
        {
            _logger.Verbose(LoggerMessages.UpdateKyc_Execution_Started, kyc);
            _logger.Debug(LoggerMessages.Validating_UpdateKyc, kyc);

            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKyc_Received, ModelState);
                return BadRequest(ModelState);
            }

            _logger.Information(LoggerMessages.UpdateKyc_Execution_Started, kyc);
            return Ok(await _kycAppilicationService.UpdateKYC(kyc));
        }

        [HttpGet("v1/kyc/documents")]
        [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> IdentityDocuments()
        {
            _logger.Verbose(LoggerMessages.KycDocumentDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.GetKycDocDetails(customerId));
        }

        [HttpPost("v1/kyc/documents")]
        [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> IdentityDocuments(List<CustomerKycDocument> documents)
        {
            _logger.Verbose(LoggerMessages.SaveKycDocments_Execution_Started, documents);
            _logger.Debug(LoggerMessages.Validating_SaveKycDocments, documents);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_SaveKycDocments_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveKycDocments_Execution_Started, documents);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.SaveKYCDocuments(documents, customerId));
        }

        [HttpPut("v1/kyc/documents")]
        [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> UpdateIdentityDocuments(List<KycDocument> documents)
        {
            _logger.Verbose(LoggerMessages.UpdateKycDocments_Execution_Started, documents);
            _logger.Debug(LoggerMessages.Validating_UpdateKycDocments);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKycDocments_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Debug(LoggerMessages.UpdateKycDocments_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.UpdateKYCDocumentsAsync(documents, customerId));
        }

        [HttpGet("v1/kyc/details")]
        // [Authorize(Roles = "Affiliate,Personal,Employee")]
        public async Task<IActionResult> CustomerKycDetails()
        {
            _logger.Verbose(LoggerMessages.KycDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.CustomerKycInfomation(customerId));
        }

        [HttpPut("v1/kyc/state")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public async Task<IActionResult> UpdateKYCDetails()
        {
            _logger.Verbose(LoggerMessages.UpdateKycState_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.UpdateKYCDetails(customerId));
        }

        #endregion KYC

        #region KYB

        [HttpGet("v1/kyb")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> BusinessDetails()
        {
            _logger.Verbose(LoggerMessages.KybDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.KybDetails(customerId));
        }

        [HttpPost("v1/kyb")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> BusinessInfo(KybDetails kyb)
        {
            _logger.Verbose(LoggerMessages.SaveKyb_Execution_Started, kyb);
            _logger.Debug(LoggerMessages.Validating_SaveKyb, kyb);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKyc_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Verbose(LoggerMessages.SaveKyb_Execution_Started, kyb);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.SaveKYB(kyb, customerId));
        }

        [HttpGet("v1/kyb/ubos")]
        [Authorize(Roles = "Affiliate,Business")]
        public IActionResult CompanyUbos()
        {
            _logger.Verbose(LoggerMessages.UboDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_kycAppilicationService.GetCompanyUboDetails(customerId, KycConstants.Ubo));
        }

        [HttpPost("v1/kyb/ubos")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> Ubos(List<CompanyOfficial> uboDetils)
        {
            _logger.Verbose(LoggerMessages.SaveUboDetails_Execution_Started, uboDetils);
            _logger.Debug(LoggerMessages.Validating_SaveUboDetails, uboDetils);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKyc_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveUboDetails_Execution_Started, uboDetils);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.SaveUboDetails(uboDetils, KycConstants.Ubo, customerId));
        }

        [HttpPut("v1/kyb/ubos")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> UpdateUbos(List<CompanyOfficial> uboDetils)
        {
            _logger.Verbose(LoggerMessages.UpdateUboDetails_Execution_Started, uboDetils);
            _logger.Debug(LoggerMessages.Validating_UpdateUboDetails, uboDetils);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateUboDetails_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.UpdateUboDetails_Execution_Started, uboDetils);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.UpdateUboDetails(uboDetils, KycConstants.Ubo, customerId));
        }

        [HttpGet("v1/kyb/directors")]
        [Authorize(Roles = "Affiliate,Business")]
        public IActionResult CompanyDirectors()
        {
            _logger.Information(LoggerMessages.CompanyDirectors);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_kycAppilicationService.GetCompanyUboDetails(customerId, KycConstants.Director));
        }

        [HttpPost("v1/kyb/directors")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> Directors(List<CompanyOfficial> uboDetils)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.SaveDirectorsDetailsObject);
                _logger.Information(LoggerMessages.SaveDirectorsDetails);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _kycAppilicationService.SaveUboDetails(uboDetils, KycConstants.Director, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/kyb/directors")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> UpdateDirectorDetails(List<CompanyOfficial> uboDetils)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.UpdateDirectorDetailsObject);
                _logger.Information(LoggerMessages.UpdateDirectorDetails);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _kycAppilicationService.UpdateUboDetails(uboDetils, KycConstants.Director, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/kyb/company")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> UpdateCompanyInfo(KybDetails kyb)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.UpdateKYBObject, kyb);
                _logger.Information(LoggerMessages.UpdateKYB);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _kycAppilicationService.UpdateKYB(kyb, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/kyb/company")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> KybDetails()
        {
            _logger.Verbose(LoggerMessages.KybDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.CompanyKybDetails(customerId));
        }


        [HttpPost("v1/createsender")]
        [AllowAnonymous]
        public async Task<IActionResult> createsender(Sender sender)
        {
            _logger.Verbose(LoggerMessages.UpdateKYCState_Execution_Started, sender);
            _logger.Debug(LoggerMessages.Validating_UpdateKYCState, sender);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKYCState_Received, ModelState);
                return BadRequest(ModelState);
            }
            var result = await _kycAppilicationService.createsender(sender);
            return Ok(result);
        }

        #endregion KYB

        #region Admin KycKyb

        [HttpGet("v1/admin/kycorkyb")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> KycList([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.Kyc_Execution_Started);
            var result = await _kycAppilicationService.KycorKybDetails(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/kycorkyb")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public async Task<IActionResult> KycList([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(LoggerMessages.Kyc_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _kycAppilicationService.KycorKybDetails(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/kycorkyb/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance,Business")]
        public async Task<IActionResult> CustomerKycKyb(Guid customerId)
        {
            var isBusiness = await _kycAppilicationService.CustomerType(customerId);
            if (isBusiness)
            {
                _logger.Verbose(LoggerMessages.KybDetails_Execution_Started);
                return Ok(await _kycAppilicationService.CompanyKybDetails(customerId));
            }
            else
            {
                _logger.Verbose(LoggerMessages.KycDetails_Execution_Started);
                return Ok(await _kycAppilicationService.CustomerKycInfomation(customerId));
            }
        }

        [HttpPut("v1/admin/kycorkyb/{id}/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateKYCState(KycStateUpdate kYCState, Guid id)
        {
            _logger.Verbose(LoggerMessages.UpdateKYCState_Execution_Started, kYCState);
            _logger.Debug(LoggerMessages.Validating_UpdateKYCState, kYCState);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKYCState_Received, ModelState);
                return BadRequest(ModelState);
            }
            var result = await _kycAppilicationService.UpdateKYCState(kYCState, id);
            return Ok(result);
        }



        #endregion Admin KycKyb

        #endregion Used


        #region SumSubCallBack
       
        [AllowAnonymous]
        [HttpPost]
        [Route("sumsubcallbackasync")]
        public async Task<IActionResult> SumsubcallBackAsync()
        {

            string payload;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                payload = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(payload))
            {
                return Ok();
            }
            var connectionString = CommonConnection.DBConnection;

            using (var connection = new SqlConnection(connectionString))
            {
                const string insertQuery = @"
            INSERT INTO Callbacklogs (CreatorUserId, CreationTime, Source, Payload)
            VALUES (@CreatorUserId, GETDATE(), @Source, @Payload)";

                using (var cmd = new SqlCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@CreatorUserId", 1);
                    cmd.Parameters.AddWithValue("@Source", "Sumsub");
                    cmd.Parameters.AddWithValue("@Payload", payload);

                    await connection.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            var id = _configuration.GetSection("kycandkybverification:ServiceBusPublisher").Value;
            await using var client = new ServiceBusClient(_configuration.GetSection("kycandkybverification:ServiceBusPublisher").Value);
            var sender = client.CreateSender(_configuration.GetSection("kycandkybverification:ServiceBusQueue").Value);
            var topic = _configuration.GetSection("kycandkybverification:ServiceBusQueue").Value;
            var subscription = _configuration.GetSection("kycandkybverification:ServiceBusPublisher").Value;
            var message = new ServiceBusMessage(payload)
            {
                SessionId = "Globalkycandkybverification",
                ContentType = "application/json", // Optional but good practice
                MessageId = Guid.NewGuid().ToString() // Optional: for tracking
            };
            await sender.SendMessageAsync(message);

            return Ok();

        }

        [AllowAnonymous]
        [HttpPost]
        [Route("v1/sumsub/callbackapi")]
        public async Task<IActionResult> CallbackAsync()
        {
            _logger.Information(CommonConstants.sumsub_callbackasync_Method_Request_Came);

            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(payload))
            {
                return Ok();
            }
            var callbackData = JsonConvert.DeserializeObject<SumsubViewModel>(payload);

            await _kycAppilicationService.MemberKycVerification(callbackData);

            _logger.Information(CommonConstants.sumsub_callbackasync_Method_Request_Completed);

            return Ok();


        }
        #endregion

        #region AccessToken

        [AllowAnonymous]
        [HttpGet("AccessToken1")]
        public IActionResult AccessToken1(string applicantId, string levelName)
        {
            levelName = GetLevalName(applicantId, levelName);

            var getApplicantResult = GetAccessToken1(applicantId, levelName).Result;
            var obj = ContentToString(getApplicantResult.Content);

            var accessTokenModel = JsonConvert.DeserializeObject<AccessTokenModel>(obj);

            return Ok(accessTokenModel);


        }

        [AllowAnonymous]
        [HttpGet("v1/Tiers/AccessToken")]
        public IActionResult TierTwoAccessToken1(string applicantId, string levelName)
        {

            var getApplicantResult = GetAccessToken1(applicantId, levelName).Result;
            var obj = ContentToString(getApplicantResult.Content);

            var accessTokenModel = JsonConvert.DeserializeObject<AccessTokenModel>(obj);

            return Ok(accessTokenModel);


        }

        [AllowAnonymous]
        [HttpGet("v1/m/business/sdklinks")]
        public IActionResult SDKAccessToken(string applicantId)
        {
            string levelName = "";
            levelName = GetLevalName(applicantId, levelName);
            var getApplicantResult = GetSdkAccessToken(applicantId, levelName).Result;
            var obj = ContentToString(getApplicantResult.Content);
            var accessTokenModel = JsonConvert.DeserializeObject<BusinessSdkLink>(obj);
            return Ok(accessTokenModel);
        }

        private async Task<HttpResponseMessage> GetSdkAccessToken(string applicantId, string levelName)
        {
            var url = "/resources/sdkIntegrations/levels/-/websdkLink";
            var requestBody = new
            {
                ttlInSecs = 600,
                levelName = levelName,
                userId = applicantId
            };
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json")
            };
            request.Headers.Add("X-App-Token", SUMSUB_APP_TOKEN);
            var response = await SendPost1(url, request).ConfigureAwait(false);
            return response;
        }

        private string GetLevalName(string applicantId, string levelName)
        {
            Guid Id = new Guid(applicantId);

            var type = _kycContext.membershipEntities
       .Where(x => x.Id == Id)
       .Select(x => x.AccountType)
       .FirstOrDefault();


            if (type != null)
            {
                var kycData = EnvConfiguration.GetENVConfiguration.config
                    .Where(c => c.Name == "Sum Sub")
                    .ToDictionary(c => c.Name, c => c.ValueorJson);

                var sumSubValue = kycData.GetValueOrDefault("Sum Sub");

                if (!string.IsNullOrEmpty(sumSubValue))
                {
                    var kycAndKybJson = JsonConvert.DeserializeObject<Dictionary<string, string>>(sumSubValue);

                    if (kycAndKybJson != null)
                    {
                        // Normalize account type
                        string accountType = type.ToLower();

                        levelName = accountType switch
                        {
                            "personal" => kycAndKybJson.GetValueOrDefault("kyc"),
                            "employee" => kycAndKybJson.GetValueOrDefault("kyc"),
                            _ => kycAndKybJson.GetValueOrDefault("kyb")
                        };
                    }
                }
            }

            // Optional: decode if needed
            levelName = Uri.UnescapeDataString(levelName ?? "");
            return levelName;
        }

        private async Task<HttpResponseMessage> GetAccessToken1(string applicantId, string levelName)
        {
            var response = await SendPost1($"/resources/accessTokens?userId={applicantId}&levelName={levelName}&ttlInSecs=600", new HttpRequestMessage()).ConfigureAwait(false);
            return response;
        }

        private static async Task<HttpResponseMessage> SendPost1(string url, HttpRequestMessage requestBody)
        {

            var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var signature = CreateSignature1(ts, HttpMethod.Post, url, RequestBodyToBytes(requestBody));

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var client = new HttpClient
            {
                BaseAddress = new Uri(SUMSUB_TEST_BASE_URL)
            };
            client.DefaultRequestHeaders.Add("X-App-Token", SUMSUB_APP_TOKEN);
            client.DefaultRequestHeaders.Add("X-App-Access-Sig", signature);
            client.DefaultRequestHeaders.Add("X-App-Access-Ts", ts.ToString());

            var response = await client.PostAsync(url, requestBody.Content).ConfigureAwait(false);
            return response;
        }
        private static byte[] RequestBodyToBytes(HttpRequestMessage requestBody)
        {
            return (requestBody == null || requestBody.Content == null) ?
                new byte[] { } : requestBody.Content.ReadAsByteArrayAsync().Result;
        }
        private static string ContentToString(HttpContent httpContent)
        {
            return httpContent == null ? "" : httpContent.ReadAsStringAsync().Result;
        }
        private static string CreateSignature1(long ts, HttpMethod httpMethod, string path, byte[] body)
        {

            var hmac256 = new HMACSHA256(Encoding.ASCII.GetBytes(SUMSUB_SECRET_KEY));

            byte[] byteArray = Encoding.ASCII.GetBytes(ts + httpMethod.Method + path);

            if (body != null)
            {
                var s = new MemoryStream();
                s.Write(byteArray, 0, byteArray.Length);
                s.Write(body, 0, body.Length);
                byteArray = s.ToArray();
            }

            return hmac256.ComputeHash(
                new MemoryStream(byteArray)).Aggregate("", (s, e) => s + String.Format("{0:x2}", e), s => s);
        }
        public class AccessTokenModel
        {
            public string? Token { get; set; }
            public string? UserId { get; set; }
        }
        private static async Task<byte[]> RequestBodyToBytesAsync(HttpRequestMessage requestBody)
        {
            return (requestBody?.Content == null)
                ? Array.Empty<byte>()
                : await requestBody.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        }

        public class BusinessSdkLink
        {
            public string? Url { get; set; }
        }

        [AllowAnonymous]
        [HttpPost("activity/sumsub")]
        public async Task<string> ActivitySumsub(ActivitiesDtos activitiesDto)
        {
            return await _kycAppilicationService.ActivitySumsub(activitiesDto);
        }
        #endregion AccessToken

        #region ShareHolder&Repersentive
        [HttpGet("v1/kyb/shareholder")]
        [Authorize(Roles = "Affiliate,Business")]
        public IActionResult CompanyShareholder()
        {
            _logger.Verbose(LoggerMessages.UboDetails_Execution_Started);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_kycAppilicationService.GetCompanyUboDetails(customerId, KycConstants.Shareholder));
        }

        [HttpPost("v1/kyb/shareholder")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> Shareholder(List<CompanyOfficial> uboDetils)
        {
            _logger.Verbose(LoggerMessages.SaveUboDetails_Execution_Started, uboDetils);
            _logger.Debug(LoggerMessages.Validating_SaveUboDetails, uboDetils);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateKyc_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveUboDetails_Execution_Started, uboDetils);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.SaveUboDetails(uboDetils, KycConstants.Shareholder, customerId));
        }

        [HttpPut("v1/kyb/shareholder")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> Updateshareholder(List<CompanyOfficial> uboDetils)
        {
            _logger.Verbose(LoggerMessages.UpdateUboDetails_Execution_Started, uboDetils);
            _logger.Debug(LoggerMessages.Validating_UpdateUboDetails, uboDetils);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.Invalid_UpdateUboDetails_Received, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.UpdateUboDetails_Execution_Started, uboDetils);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.UpdateUboDetails(uboDetils, KycConstants.Shareholder, customerId));
        }

        [HttpGet("v1/kyb/representative")]
        [Authorize(Roles = "Affiliate,Business")]
        public IActionResult CompanyRepresentative()
        {
            _logger.Information(LoggerMessages.CompanyDirectors);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_kycAppilicationService.GetCompanyUboDetails(customerId, KycConstants.Representative));
        }

        [HttpPost("v1/kyb/representative")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> Representative(List<CompanyOfficial> uboDetils)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.SaveDirectorsDetailsObject);
                _logger.Information(LoggerMessages.SaveDirectorsDetails);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _kycAppilicationService.SaveUboDetails(uboDetils, KycConstants.Representative, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/kyb/representative")]
        [Authorize(Roles = "Affiliate,Business")]
        public async Task<IActionResult> UpdateRepresentativeDetails(List<CompanyOfficial> uboDetils)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.UpdateDirectorDetailsObject);
                _logger.Information(LoggerMessages.UpdateDirectorDetails);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                return Ok(await _kycAppilicationService.UpdateUboDetails(uboDetils, KycConstants.Representative, customerId));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }
        #endregion

        #region beneficiaries

        [HttpGet("v1/beneficiaries")]
        public async Task<IActionResult> BeneficiariesLu(string beneficiaryType)
        {
            //_logger.Information(CommonLoggers.BeneficiariesLuExecutionStarted, customerId, beneficiaryType);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _kycAppilicationService.BeneficiariesLu(customerId, beneficiaryType));

        }

        [HttpGet("v1/uboDetails")]
        public async Task<IActionResult> UboDetails(Guid id)
        {
            //_logger.Information(commonlo.GetUboDetails_Execution_Started);
            return Ok(await _kycAppilicationService.GetUboDetails(id));

        }

        #endregion

        #region SumSub Transactions
        [AllowAnonymous]
        [HttpPatch]
        [Route("sumsubaddersschange/{applicantId}")]
        public IActionResult SumsubAdderssChange(SumsubAddress address, string applicantId)
        {
           
             
                return Ok(_kycAppilicationService.SumsubAdderssChange(address, applicantId));
           
        }



        [HttpPost]
        [Route("sumsubWalletAddressScore")]
        [AllowAnonymous]
        public async Task<IActionResult> sumsubWalletAddressScore(SumsubWalletAddressScore sumsubWalletAddress)
        {

                return Ok(await _kycAppilicationService.sumsubWalletAddressScore(sumsubWalletAddress));
           
        }


        [HttpPost]
        [Route("SumsubSubmitTransaction")]
        [AllowAnonymous]
        public async Task<IActionResult> SumsubSubmitTransaction(SubmitSumsubScrore SumsubsubmitScrore)
        {
          
               
                return Ok(await _kycAppilicationService.SumsubSubmitTransaction(SumsubsubmitScrore));
           
        }

        [HttpPost]
        [Route("SumsubTransactionStateChange")]
        [AllowAnonymous]
        public async Task<IActionResult> SumsubTransactionStateChange(SubmitSumsubScrore Sumsubstatechange)
        {
             
                return Ok(await _kycAppilicationService.SumsubTransactionStateChange(Sumsubstatechange));
           
        }


        [HttpPut]
        [Route("ReScoreTransaction")]
        [AllowAnonymous]
        public async Task<IActionResult> ReScoreTransaction(ReScoreSumsubTransaction reScoreSumsub)
        {
           
                return Ok(await _kycAppilicationService.ReScoreTransactions(reScoreSumsub));
           
        }

        [HttpGet]
        [Route("GetSumsubScore/{kytTxnId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSumsubScore(string kytTxnId)
        {
            
                return Ok(await _kycAppilicationService.GetSumsubScore(kytTxnId));
           
        }

        [HttpGet]
        [Route("SumSubScore/{type}")]
        [AllowAnonymous]
        public async Task<IActionResult> SumSubScore(string type)
        {
              
                return Ok(await _kycAppilicationService.SumSubScore(type));
          
        }

        [HttpPost]
        [Route("TravelRule")]
        [AllowAnonymous]
        public async Task<IActionResult> TravelRuleTransaction(SubmitSumsubScrore SumsubsubmitScrore)
        {


            return Ok(await _kycAppilicationService.TravelRuleTransaction(SumsubsubmitScrore));

        }
        #endregion
    }
}