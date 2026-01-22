
using Azure.Identity;
using Core.API.Modules.Common.ViewModel;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Infra;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.ViewModel;
using System.Text.Json;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using static Yellowblock.Utils.EmailClient;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.CaseManagement
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class CaseController : ControllerBase
    {
        private readonly ICaseApplicationService _caseApplicationService;
        private readonly ILogger _logger;

        public CaseController(ICaseApplicationService caseApplicationService, ILogger logger)
        {
            _caseApplicationService = caseApplicationService;
            _logger = logger;

        }

        #region Cases Admin


        [HttpGet("v1/admin/cases/{id}")] 
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerCases(Guid id)
        {
            _logger.Verbose(LoggerMessages.GetAdminCasesCalledInController, id);
            return Ok(await _caseApplicationService.GetCase(id));
        }

        [HttpPost("v1/admin/case")] 
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> SaveCases(Case cases) 
        {
            _logger.Verbose(LoggerMessages.SaveCasesCalledInController, cases);
            _logger.Debug(LoggerMessages.ValidatingCasesInController, cases);
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.SaveCasesCaseMethodExecutionStarted, cases);
                return Ok(await _caseApplicationService.SaveCases(cases));
            }
            return BadRequest(string.Join("; ", ModelState.Values
               .SelectMany(x => x.Errors)
               .Select(x => x.ErrorMessage)));
        }

        [HttpGet("v1/admin/cases")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Cases([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(LoggerMessages.AdminCasesCalledInController);
            var result =await (await _caseApplicationService.GetCaseK()).ToDataSourceResultAsync(request);
          
            
            foreach (var item in (result.Data as IEnumerable<CaseSummary>)!)
            {
                item.Email = !string.IsNullOrEmpty(item.Email)
                    ? AesEncryptDecrypt.EncryptString(item.Email)
                    : string.Empty;
            }

            return Ok(result);
        }

        [HttpGet("v1/admin/CustomerCases/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult Customercase([DataSourceRequest] DataSourceRequest request, Guid customerId)
        {
            _logger.Verbose(LoggerMessages.AdminCasesCalledInController);
            return Ok(_caseApplicationService.Customercase(customerId).ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/cases/assigned")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult MyCases([DataSourceRequest] DataSourceRequest request) 
        {
            _logger.Verbose(LoggerMessages.GetMyCasesCalledInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(_caseApplicationService.GetMyCaseK(customerId).ToDataSourceResult(request));
        }

        [HttpPut("v1/admin/case")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> UpdateCases(Case cases)
        {
            _logger.Verbose(LoggerMessages.UpdateCasesCalledIncontroller, cases);
            _logger.Debug(LoggerMessages.ValidatingUpdateCasesInController, cases);
            if (ModelState.IsValid)
            {
                _logger.Information(LoggerMessages.UpdateCasesCaseMethodExecutionStarted, cases);
                return Ok(await _caseApplicationService.UpdateCases(cases));
            }
            return BadRequest(string.Join("; ", ModelState.Values
               .SelectMany(x => x.Errors)
               .Select(x => x.ErrorMessage)));
        }

        [HttpPut("v1/admin/cases/{id}/state")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CaseStatusUpdate(CaseStatus caseAlertsStatus, Guid id)
        {
            _logger.Verbose(LoggerMessages.CaseStatusUpdateCalledInController, caseAlertsStatus, id);
            _logger.Debug(LoggerMessages.ValidatingCaseStatusUpdateInController, caseAlertsStatus, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.InvalidCaseStatusInController, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.CaseStatusUpdateExecutionStarted, caseAlertsStatus, id);
            return Ok(await _caseApplicationService.CaseStatusUpdate(caseAlertsStatus, id));
        }


        [HttpGet("v1/admin/cases/customer/{id}")] 
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerCase(Guid id)
        {
            _logger.Verbose(LoggerMessages.CustomerCaseCalledInController, id);
            return Ok(await _caseApplicationService.CreateCase(id, "customer"));
        }

        [HttpGet("v1/admin/cases/payee/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> PayeeCases(Guid id)
        {
            _logger.Verbose(LoggerMessages.PayeeCasesCalledIncontroller, id);
            return Ok(await _caseApplicationService.CreateCase(id, "payees"));
        }

        [HttpGet("v1/admin/cases/transaction/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> TransactionCases(Guid id)
        {
            _logger.Verbose(LoggerMessages.TransactionCasesCalledIncontroller, id);
            return Ok(await _caseApplicationService.CreateCase(id, "transaction"));
        }

        [HttpGet("v1/admin/cases/{id}/messages")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult GetAdminDocumentsMessagesById(Guid id)
        {
            _logger.Verbose(LoggerMessages.AdminDocumentsMessagesCalledInController, id);
            return Ok(_caseApplicationService.GetMessages(id));
        }

        [HttpPost("v1/admin/cases/{id}/messages")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> SaveAdminMessages(Message model, Guid id) // caseid -> id need to add
        {
            _logger.Verbose(LoggerMessages.SaveAdminMessagesCalledInController, model, id);
            _logger.Debug(LoggerMessages.ValidatingSaveAdminMessagesInController, model, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.InvalidMessageIncontroller, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveMessagesExecutionStarted, model, id);
            return Ok(await _caseApplicationService.SaveMessages(model, model.CustomerId ?? Guid.Empty, id));
        }


        [HttpDelete("v1/admin/cases/assignees/{id}")]  // caseid missing(not required. because id is the assigners id not userid)
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DeleteCaseAssigners(Guid id)
        {
            _logger.Information(LoggerMessages.DeleteCaseAssignersExecutionStarted);
            return Ok(await _caseApplicationService.DeleteCaseAssigners(id));
        }

        #endregion Cases Admin

        #region Admin Cases Templates

        [HttpGet("v1/admin/templates")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public IActionResult CaseTemplates([DataSourceRequest] DataSourceRequest request) // meed to check template viewmodel same or not
        {
            _logger.Verbose(LoggerMessages.CaseTemplatesCalledInController);
            return Ok(_caseApplicationService.GetCaseTemplates().ToDataSourceResult(request));
        }

        [HttpPost("v1/admin/templates")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> SaveCaseTemplate(Template caseTemplate) // need to duplicate for update
        {
            _logger.Verbose(LoggerMessages.SaveCaseTemplateCalledInController, caseTemplate);
            _logger.Debug(LoggerMessages.ValidatingSaveCaseTemplateInController, caseTemplate);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.InvalidCaseTemplateIncontroller, ModelState);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveCaseTemplateExecutionStarted, caseTemplate);
            return Ok(await _caseApplicationService.SaveCaseTemplate(caseTemplate));
        }

        [HttpDelete("v1/admin/templates/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DeleteTemplate(Guid id)
        {
            _logger.Information(LoggerMessages.DeleteTemplateExecutionStarted);
            return Ok(await _caseApplicationService.DeleteTemplate(id));
        }

        #endregion Admin Cases Templates

        #region User Cases

        [HttpGet("v1/cases/alerts")] 
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> DashboardNotices()
        {
            _logger.Verbose(LoggerMessages.DashboardNoticesCalledIncontroller);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _caseApplicationService.GetDashboardNotices(customerId));
        }

        [HttpGet("v1/cases/{id}")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> GetCase(Guid id)
        {
            _logger.Verbose(LoggerMessages.GetCaseExecutionStarted);
            return Ok(await _caseApplicationService.GetCase(id));
        }

        [HttpGet("v1/cases/{id}/messages")] 
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public IActionResult GetUserDocumentsMessagesById(Guid id)
        {
            _logger.Verbose(LoggerMessages.UserDocumentsMessagesCalledInService, id);
            return Ok(_caseApplicationService.GetMessages(id));
        }

        [HttpPost("v1/case/{id}/message")] 
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SaveUserMessages(UserMessage model, Guid id)
        {
            _logger.Verbose(LoggerMessages.SaveUserMessagesCalledIncontroller, model, id);
            _logger.Debug(LoggerMessages.ValidatingSaveUserMessagesIncontroller, model, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.InvalidUserMessagesInController, model, id);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveUserMessagesExecutionStarted, model, id);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _caseApplicationService.SaveMessages(model, customerId, id));
        }
        [HttpPost("v1/admin/case/{id}/message")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> SaveAdminMessages(UserMessage model, Guid id)
        {
            _logger.Verbose(LoggerMessages.SaveUserMessagesCalledIncontroller, model, id);
            _logger.Debug(LoggerMessages.ValidatingSaveUserMessagesIncontroller, model, id);
            if (!ModelState.IsValid)
            {
                _logger.Warning(LoggerMessages.InvalidUserMessagesInController, model, id);
                return BadRequest(ModelState);
            }
            _logger.Information(LoggerMessages.SaveUserMessagesExecutionStarted, model, id);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            return Ok(await _caseApplicationService.SaveMessages(model, customerId, id));
        }

        //[HttpPost("v1/admin/case/{id}/message")]
        //[Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        //public async Task<IActionResult> SaveAdminMessages(UserMessage model, Guid id)
        //{
        //    _logger.Verbose(LoggerMessages.SaveUserMessagesCalledIncontroller, model, id);
        //    _logger.Debug(LoggerMessages.ValidatingSaveUserMessagesIncontroller, model, id);
        //    if (!ModelState.IsValid)
        //    {
        //        _logger.Warning(LoggerMessages.InvalidUserMessagesInController, model, id);
        //        return BadRequest(ModelState);
        //    }
        //    _logger.Information(LoggerMessages.SaveUserMessagesExecutionStarted, model, id);
        //    var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
        //    return Ok(await _caseApplicationService.SaveMessages(model, customerId, id));
        //}

        [HttpGet("v1/cases")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> MemebrCases([DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(LoggerMessages.MemberCasesCalledInController);
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _caseApplicationService.GetCasesK(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/customers/{customerId}/cases")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CustomerAdminCases(Guid customerId, [DataSourceRequest] DataSourceRequest request)
        {
            _logger.Verbose(LoggerMessages.MemberCasesCalledInController);
            var result = await _caseApplicationService.GetCasesK(customerId);
            return Ok(result.ToDataSourceResult(request));
        }

        #endregion User Cases

        #region Kpis

        [HttpGet("v1/Cases/kpi")]
        [Authorize(Roles = "Affiliate,Business,Personal,Employee")]
        public async Task<IActionResult> CaseKpi()
        {
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Verbose(LoggerMessages.AdminCasesCalledInController);
            return Ok(await _caseApplicationService.CaseKPI(customerId,null));
        }

        [HttpGet("v1/admin/Case/kpi")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> AdminCaseKpi()
        {
            _logger.Verbose(LoggerMessages.AdminCasesCalledInController);
            return Ok(await _caseApplicationService.CaseKPI(Guid.Empty,null));
        }

        [HttpGet("v1/admin/Cases/kpi/{customerId}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CaseKpi(Guid customerId)
        {
            _logger.Verbose(LoggerMessages.AdminCasesCalledInController);
            return Ok(await _caseApplicationService.CaseKPI(customerId, "complainace"));
        }

        #endregion

        #region


        [HttpGet("v1/admin/tickets")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetTicket([DataSourceRequest] DataSourceRequest request)
        {
            var email = PermissionAuthrization.fetchCustomerData().Email;
            var cutomerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            _logger.Verbose(LoggerMessages.AdminTicketsCalledInController);
            var result = await _caseApplicationService.GetAllTicketsAsync(email, cutomerId);
            return Ok(result.ToDataSourceResult(request));
        }

        [HttpGet("v1/admin/tickets/{id}")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            _logger.Verbose(LoggerMessages.AdminTicketsCalledInController);
            var email = PermissionAuthrization.fetchCustomerData().Email;
            var cutomerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var result = await _caseApplicationService.GetTicketByIdAsync(id, email, cutomerId);
            var json = JsonSerializer.Deserialize<JsonElement>(result);
            return Ok(json);
        }

        [HttpPost("v1/ticket/{id}/reply")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> ReplyToTicket(int id, [FromBody] ReplyRequest req)
        {
            _logger.Verbose(LoggerMessages.AdminTicketsCalledInController);
            var email = PermissionAuthrization.fetchCustomerData().Email;
            var cutomerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            var uploadTokens = new List<string>();
            if (req.Message == null || req.Message == string.Empty)
            { 
                throw new DomainException(LoggerMessages.SendMessageisrequired);
            }
            if (req.Attachments != null)
            {
                foreach (var file in req.Attachments)
                {
                    var token = await _caseApplicationService.UploadFileAsync(
                        file.url,
                        file.FileName
                    );

                    uploadTokens.Add(token);
                }
            }
            var result = await _caseApplicationService.AddCommentAsync(id, req, email, uploadTokens, cutomerId);
            var json = JsonSerializer.Deserialize<JsonElement>(result);
            return Ok(json);
        }

        [HttpPost("v1/ticket/create")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> CreateTicket([FromBody] TicketRequest req)
        {
            var email = PermissionAuthrization.fetchCustomerData().Email;
            var customerId = PermissionAuthrization.fetchCustomerData().CustomerId;
            ModelValidation(req);
            //// Convert JSON string to object
            //TicketRequest ticketRequest;
            //ticketRequest = JsonSerializer.Deserialize<TicketRequest>(req, new JsonSerializerOptions
            //{
            //    PropertyNameCaseInsensitive = true
            //});

            //if (ticketRequest == null)
            //    return BadRequest("Deserialization failed: ticketRequest is null");
            var uploadTokens = new List<string>();

            if (req.Attachments != null)
            {
                foreach (var file in req.Attachments)
                {
                    var token = await _caseApplicationService.UploadFileAsync(
                        file.url,
                        file.FileName
                    );

                    uploadTokens.Add(token);
                }
            }

            var result = await _caseApplicationService.CreateTicketAsync(req, email, uploadTokens, customerId);

            var json = JsonSerializer.Deserialize<JsonElement>(result);
            return Ok(json);
        }

        [HttpGet("v1/ticket/attachment/download")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> DownloadZendeskAttachment([FromQuery] string contentUrl)   
        {
            try
            {
                var result = await _caseApplicationService.DownloadAttachmentAsync(contentUrl);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        private void ModelValidation(TicketRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Subject))
            {
                throw new DomainException(LoggerMessages.Subjectisrequired);
            }

            if (string.IsNullOrWhiteSpace(req.Description))
            {
                throw new DomainException(LoggerMessages.Messageisrequired);
            }

            if (string.IsNullOrWhiteSpace(req.Priority))
            {
                throw new DomainException(LoggerMessages.Priorityisrequired);
            }
        }

        #endregion

    }
}