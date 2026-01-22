using Core.API.Modules.Common.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Common.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Common
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly ICommonApplicationService _commonApplicationService;

        public NotificationController(ICommonApplicationService commonApplicationService, ILogger logger)
        {
            _commonApplicationService = commonApplicationService;
            _logger = logger;
        }

        [HttpGet("v1/notifications")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business,Agent")]
        public async Task<IActionResult> Notifications(int pageSize, int pageNo, string? search)
        {
            _logger.Information(LoggerMessages.GetNotoificationsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var lstNotifications = await _commonApplicationService.Notifications(customerId, pageSize, pageNo, search, "Customer");
            return Ok(lstNotifications);
        }

        [HttpGet("v1/admin/notifications")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminNotifications(int pageSize, int pageNo, string? search)
        {
            _logger.Information(LoggerMessages.GetNotoificationsExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var lstNotifications = await _commonApplicationService.Notifications(customerId, pageSize, pageNo, search, "Admin");
            return Ok(lstNotifications);
        }

        [HttpPut("v1/read")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public async Task<IActionResult> UpdateReadCount()
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.UpdateReadCountExecutionStarted);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                await _commonApplicationService.UpdateReadCount(customerId, "Customer");
                return Ok();
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }


        [HttpPut("v1/admin/read")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateAdminReadCount()
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.UpdateReadCountExecutionStarted);
                await _commonApplicationService.UpdateReadCount(Guid.Empty,"Admin");
                return Ok();
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }
        


        [HttpPost("v1/M/token")]
        //[Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public async Task<IActionResult> SaveUserToken(Token token)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.SaveUserTokenExecutionStarted, token);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                await _commonApplicationService.SaveUserToken(token, customerId);
                return Ok();
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        [HttpPost("v1/M/deletetoken")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public async Task<IActionResult> DeleteUserToken(Token token)
        {
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.DeleteUserTokenExecutionStarted, token);
                var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
                await _commonApplicationService.DeleteUserToken(token, customerId);
                return Ok("User token deleted successfully");
            }
            return BadRequest(string.Join("; ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage)));
        }

        
        [HttpGet("v1/UnReadCount")]
        [Authorize(Roles = "Affiliate,Personal,Employee,Business")]
        public async Task<IActionResult> UnReadCount()
        {

             _logger.Information(LoggerMessages.UnReadCountExecutionStarted);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var UnReadCount = await _commonApplicationService.UnReadCount(customerId);
             return Ok(UnReadCount);
            
        }

    }
}