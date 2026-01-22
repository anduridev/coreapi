using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NeoBankContainers.Services.Core.API.Modules.Import.ApplicationService;
using NeoBankContainers.Services.Core.API.Modules.Import.Infra;
using Yellowblock.Utils;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Controllers.Import
{
    [Route("api")]
    [ApiController]
    public class ImportController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IImportService _importService;
        public const string Permission_view = "View";
        public const string Admin_App = "Admin";
        public const string Feature_Import = "Import";

        public ImportController(IImportService importService, ILogger logger)
        {
            _importService = importService;
            _logger = logger;
        }

        #region Raju

        [HttpGet("v1/admin/import")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<IActionResult> Imports([DataSourceRequest] DataSourceRequest request)
        {
            PermissionAuthrization.CheckAuthrization(Feature_Import, Permission_view, Admin_App);

            _logger.Information(ImportConstants.ImportKExecutionStarted);
            var query = await _importService.Imports();
            return Ok(query.ToDataSourceResult(request));
        }

        [HttpPost("v1/admin/import")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> ImportExcel(Modules.Import.ViewModels.Import importUserVm)
        {
            _logger.Information(ImportConstants.SaveMerchantExecutionStarted);
            return await _importService.ImportExcel(importUserVm);
        }

        [HttpGet("v1/admin/imports/{id}/failed")]
        [Authorize(Roles = "Admin,Finance,Support,Compliance")]
        public async Task<string> ImportDowanLoad(Guid id)
        {
            _logger.Information(ImportConstants.ImportsDowanLoadExecutionStarted);
            return await _importService.ImportDowanLoad(id, "failed");
        }

        #endregion Raju

    }
}