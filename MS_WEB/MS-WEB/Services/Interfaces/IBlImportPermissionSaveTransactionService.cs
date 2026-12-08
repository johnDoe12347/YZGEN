using MS_WEB.Pages.MS008;

namespace MS_WEB.Services.Interfaces
{
    public interface IBlImportPermissionSaveTransactionService
    {
        public ValueTask ExecuteAsync(ImportPermittedBlContainer importPermitedBl);
    }
}
