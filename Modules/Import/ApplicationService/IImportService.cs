using NeoBankContainers.Services.Core.API.Modules.Import.ViewModels;

namespace NeoBankContainers.Services.Core.API.Modules.Import.ApplicationService
{
    public interface IImportService
    {
        #region used

        Task<List<ImportDetails>> Imports();

        Task<string> ImportDowanLoad(Guid id, string state);

        Task<string> ImportExcel(ViewModels.Import importUserVm);

        #endregion used

    }
}