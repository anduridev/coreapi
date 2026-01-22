using Core.API.Modules.Common.ViewModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Common.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;

namespace NeoBankContainers.Services.Core.API.Controllers.Payee
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class PayeeController : ControllerBase
    {
        private readonly ICommonApplicationService _commonAppService;
        private readonly Serilog.ILogger _logger;

        public PayeeController(ICommonApplicationService commonAppService, Serilog.ILogger logger)
        {
            _commonAppService = commonAppService;
            _logger = logger;
        }

        #region Used


        [HttpGet("v1/payees/branches")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetBranches(string bankname)
        {
            _logger.Verbose(CommonLoggers.GetBranchesExecutionStarted);
            var branches = await _commonAppService.GetBranches(bankname);
            return Ok(branches);
        }

        [HttpGet("v1/payees/providerbanks")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CountryWithBanks(string country)
        {
            _logger.Verbose(CommonLoggers.PayeeCountryWithBanksExecutionStarted);
            var countryWithBanks = await _commonAppService.CountryWithBanks(country);
            return Ok(countryWithBanks);
        }


        [HttpPost("v1/payees/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/fiat,customerid:v1/payees/kpi,customerid:v1/Payee/summary/transactions")]
        public async Task<IActionResult> CreateFiatPayee(PayeeFiat payeeFiat)
        {
            _logger.Verbose(CommonLoggers.PayeetSaveExecutionStarted, payeeFiat);
            _logger.Debug(CommonLoggers.ValidatingPayeeFiatInController, payeeFiat);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidPayeeFiatInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.CreateFiatPayeeExecutionStarted, payeeFiat);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.CreateFiatPayee(payeeFiat, customerId));
        }

        [HttpGet("v1/payees/wallets/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFiatPayees([DataSourceRequest] DataSourceRequest request, string? search)
        {
            _logger.Verbose(CommonLoggers.GetPayeesFiatCalledInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var fiatPayees = await _commonAppService.GetFiatPayees(customerId, null, search ?? string.Empty, null, "payees");
            return Ok(fiatPayees.ToDataSourceResult(request));
        }


        [HttpGet("v1/payees/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFiatPayees(string? currency,string? feature)
        {
            _logger.Verbose(CommonLoggers.GetPayeesFiatCalledInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var fiatPayees = await _commonAppService.GetFiatPayees(customerId, currency ?? string.Empty, null, false, feature);
            return Ok(fiatPayees);
        }

        [HttpGet("v1/payees/fiat/{id}/view")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PayeeFiatDetails(Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeFiatDetailsCalledInController, id);
            bool isadmin = true;
            return Ok(await _commonAppService.PayeeFiatDetails(id, isadmin));
        }

        [HttpGet("v1/payees/recipient/{ScreenName}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetFiatPayeesRecipient(string ScreenName)
        {
            _logger.Verbose(CommonLoggers.GetPayeesFiatCalledInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var fiatPayees = await _commonAppService.GetFiatPayeesRecipient(ScreenName);
            return Ok(fiatPayees);
        }

        [HttpGet("v1/payees/fiat/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PayeeFiatView(Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeFiatDetailsCalledInController, id);
            return Ok(await _commonAppService.PayeeFiatView(id));
        }

        [HttpPut("v1/payees/fiat")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/fiat,customerid:v1/payees/kpi,customerid:v1/Payee/summary/transactions")]
        public async Task<IActionResult> UpdateFiatPayee([FromBody] PayeeFiat payeeFiat)
        {
            _logger.Verbose(CommonLoggers.PayeetUpdateExecutionStarted, payeeFiat);
            _logger.Debug(CommonLoggers.ValidatingUpdateFiatPayee, payeeFiat);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidUpdateFiatPayee, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.UpdateFiatPayeeExecutionStarted, payeeFiat);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.UpdateFiatPayee(payeeFiat, customerId));
        }

        [HttpPost("v1/payees/crypto")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto,customerid:v1/payees/kpi,customerid:v1/Payee/summary/transactions")]
        public async Task<IActionResult> CreateCryptoPayee(PayeeCrypto payeeCrypto)
        {
            _logger.Verbose(CommonLoggers.PayeeCryptoCalledInController, payeeCrypto);
            _logger.Debug(CommonLoggers.ValidatingPayeeCryptoInController, payeeCrypto);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidPayeeCryptoInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.PayeeCryptoExecutionStarted, payeeCrypto);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.CreateCryptoPayee(payeeCrypto, customerId));
        }

        [HttpPut("v1/payees/crypto")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto,customerid:v1/payees/kpi,customerid:v1/Payee/summary/transactions")]
        public async Task<IActionResult> UpdateCryptoPayee(PayeeCrypto payeeCrypto)
        {
            _logger.Verbose(CommonLoggers.PayeeCryptoCalledInController, payeeCrypto);
            _logger.Debug(CommonLoggers.ValidatingPayeeCryptoInController, payeeCrypto);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidPayeeCryptoInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.PayeeCryptoExecutionStarted, payeeCrypto);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.UpdateCryptoPayee(payeeCrypto, customerId));
        }

        [HttpGet("v1/payees/wallets/crypto")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetCryptoPayees([DataSourceRequest] DataSourceRequest request, string? coin, string? netWork, string? search)
        {
            _logger.Verbose(CommonLoggers.GetPayeesCryptoExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var payeesCrypto = await _commonAppService.GetCryptoPayees(customerId, netWork, search, null,"payees",null);
            return Ok(payeesCrypto.ToDataSourceResult(request));
        }

        [HttpGet("v1/payees/crypto")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetCryptoWalletsPayees(string? netWork, string? search, string? action)
        {
            _logger.Verbose(CommonLoggers.GetPayeesCryptoExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var payeesCrypto = await _commonAppService.GetCryptoPayees(customerId, netWork, null, false, null, action);
            return Ok(payeesCrypto);
        }

        [HttpGet("v1/payees/crypto/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> PayeeCryptoDetails(Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeCryptoDetailsCalledInController, id);
            bool isadmin = false;
            return Ok(await _commonAppService.PayeeCryptoDetails(id, isadmin));
        }

        
        

        [HttpGet("v1/payees/payments")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IDictionary<string, List<PaymentLinkJson>>> PaymentFields(string name)
        {
            _logger.Verbose(CommonLoggers.PaymentFieldsCalledInController, name);
            return await _commonAppService.PaymentFields(name);
        }

        [HttpPut("v1/payees/{id}/enable")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto,customerid:v1/payees/wallets/fiat")]
        public async Task<IActionResult> PayeeEnable(EnableDisable model, Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeEnableCalledInController, model, id);
            _logger.Debug(CommonLoggers.ValidatingPayeeEnableInController, model, id);
            if (ModelState.IsValid)
            {
                _logger.Information(CommonLoggers.PayeeEnableExecutionStarted, model, id);
                return Ok(await _commonAppService.ActiveInactive(model, id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/payees/{id}/disable")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto,customerid:v1/payees/wallets/fiat")]
        public async Task<IActionResult> PayeeDisable(EnableDisable model, Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeDisableCalledInController, model, id);
            _logger.Debug(CommonLoggers.ValidatingPayeeDisableInController, model, id);
            if (ModelState.IsValid)
            {
                _logger.Information(CommonLoggers.PayeeDisableExecutionStarted, model, id);
                return Ok(await _commonAppService.ActiveInactive(model, id));
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/iban/{iban}/validate")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult IbanAccountDetails(string iban)
        {
            _logger.Verbose(CommonLoggers.IbanAccountDetailsCalledInController, iban);
            return Ok(_commonAppService.IbanAccountDetails(iban));
        }

        [HttpPost("v1/payees/deposit/sathositest")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto")]
        public async Task<IActionResult> SathosiTestDeposit(SathosiSelfSigned saveselfsigneddto)
        {
            _logger.Verbose(CommonLoggers.SathosiTestDepositCalledInController, saveselfsigneddto);
            _logger.Debug(CommonLoggers.ValidatingSathosiTestDepositInController, saveselfsigneddto);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidSathosiTestDepositInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.SathosiTestDepositExecutionStarted, saveselfsigneddto);
            return Ok(await _commonAppService.SathosiTestDeposit(saveselfsigneddto, "Satoshi Test"));
        }

        [HttpPost("v1/payees/deposit/selfsigned")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto")]
        public async Task<IActionResult> SelfSignedDeposit(SathosiSelfSigned saveselfsigneddto)
        {
            _logger.Verbose(CommonLoggers.SelfSignedDepositCalledIncontroller, saveselfsigneddto);
            _logger.Debug(CommonLoggers.ValidatingSelfSignedDepositInController, saveselfsigneddto);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidSelfSignedDepositInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.SelfSignedDepositExecutionStarted, saveselfsigneddto);
            return Ok(await _commonAppService.SathosiTestDeposit(saveselfsigneddto, "Self"));
        }

        [HttpGet("v1/payees/deposit/sathositest/{coin}/{network}/{address}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetSelfSignedDetails(string coin, string network, string address)
        {
            _logger.Verbose(CommonLoggers.SelfSignedDetailsExecutionStarted, network, address);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.GetSelfSignedDetails(coin,network, address, customerId));
        }

        [HttpGet("v1/payees/deposit/sathositest/{network}/{address}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetSelfSignedDetails(string network, string address)
        {
            _logger.Verbose(CommonLoggers.SelfSignedDetailsExecutionStarted, network, address);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _commonAppService.GetSelfSignedDetailsData(network, address, customerId));
        }

        [HttpGet("v1/payees/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetPayeeKpis()
        {
            _logger.Verbose(CommonLoggers.GetPayeesKpisExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var kpis = await _commonAppService.GetPayeeKpis(customerId);
            return Ok(kpis);
        }

        [HttpGet("v1/payees/customers/kyc")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> KYCInformation()
        {
            _logger.Verbose(CommonLoggers.KYCInformationExecutionStarted);
            return Ok(await _commonAppService.KYCInformation());
        }

        [HttpGet("v1/admin/customers/{customerId}/payees")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerPayees([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            _logger.Verbose(CommonLoggers.CustomerPayeesExecutionStarted);
            var payees = await _commonAppService.CustomerPayees(customerId);
            return Ok(payees.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/payees")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminPayees([DataSourceRequest] DataSourceRequest request, Guid customerId, string search, DateTime? fromDate, DateTime? toDate)
        {
            _logger.Verbose(CommonLoggers.AdminPayeesCalledIncontroller, customerId, search, fromDate, toDate);
            var result = await _commonAppService.AdminPayees(customerId, fromDate, toDate, search);
            return Ok(result.ToDataSourceResult(request));
        }
        [HttpGet("v1/admin/payees/crypto/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> PayeeAdminCryptoDetails(Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeCryptoDetailsCalledInController, id);
            bool isadmin = true;
            return Ok(await _commonAppService.PayeeCryptoDetails(id,isadmin));
        }
        [HttpGet("v1/admin/payees/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminPayeeDetails(Guid id)
        {
            _logger.Verbose(CommonLoggers.PayeeDetailsExecutionStarted, id);
            bool isadmin = false;
            return Ok(await _commonAppService.PayeeFiatDetails(id, isadmin));
        }

        [HttpPut("v1/admin/payees/{id}/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        [RedisCacheEvict("customerid:v1/payees/wallets/crypto,customerid:v1/payees/wallets/fiat")]
        public async Task<IActionResult> AddresstatusUpdate(PayeeState addressbookStatus, Guid id)
        {
            _logger.Verbose(CommonLoggers.AddresstatusUpdateCalledInController, addressbookStatus);
            _logger.Debug(CommonLoggers.ValidatingAddresstatusUpdateInController, addressbookStatus);
            if (!ModelState.IsValid)
            {
                _logger.Warning(CommonLoggers.InvalidAddresstatusUpdateInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(CommonLoggers.AddresstatusUpdateExecutionStarted, addressbookStatus);
            return Ok(await _commonAppService.AddresstatusUpdate(addressbookStatus, id));
        }



        [HttpGet("v1/admin/Payee/kpi/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerPayeeKPI(Guid customerId)
        {
            return Ok(await _commonAppService.CustomerKPI(customerId));
        }

        [HttpGet("v1/admin/Payee/kpi")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomersPayeeKPI()
        {
            return Ok(await _commonAppService.CustomerKPI());
        }

        [HttpGet("v1/Payee/summary/transactions")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetTransactionsLineGraph(int? days)
        {
            _logger.Verbose(CommonLoggers.TransactionsLineGraphMethodExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var transactionsGraph = await _commonAppService.TransactionLineGraph(customerId, days);
            return Ok(transactionsGraph);
        }
        #endregion Used


        #region Update the payee's provider status
        [AllowAnonymous]
        [HttpPost("v1/updatepayeestatus")]
        public async Task<IActionResult> UpdatePayeeStatus(UpdatePayeeStatus updatePayeeStatus)
        {
            return Ok(await _commonAppService.UpdatePayeeStatus(updatePayeeStatus));
        }

        [HttpGet("v1/payeestatusinfo/{id}")]
        public async Task<IActionResult> PayeeStatusInfo(Guid id)
        {
            return Ok(await _commonAppService.PayeeStatusInfo(id));
        }
        [HttpGet("v1/admin/payeestatusinfo/{id}")]
        public async Task<IActionResult> AdminPayeeStatusInfo(Guid id)
        {
            return Ok(await _commonAppService.PayeeStatusInfo(id));
        }
        #endregion
    }
}