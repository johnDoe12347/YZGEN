using MS_WEB.Pages.MS008;

namespace MS_WEB.Services.Interfaces
{
    public interface IContainerImportPermissionSaveTransactionService
    {
        public ValueTask ExecuteAsync(ImportPermittedBlContainer importPermitedContainer);
    }
}
