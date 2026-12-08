using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IInspectionSaveTransactionService
    {
        public ValueTask SaveAsync(MstInspection inspection, MstContainer container, List<MstPermission>? mstPermissions, bool isUpdate);
        public ValueTask UpdateMstContainerAsync(MstContainer selectedContainer, MstContainer mstContainer);
    }
}
