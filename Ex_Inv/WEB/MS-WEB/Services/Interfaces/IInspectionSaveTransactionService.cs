using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IInspectionSaveTransactionService
    {
        public ValueTask SaveAsync(MstInspection inspection, MstContainer container, MstPermission? permission);
    }
}
