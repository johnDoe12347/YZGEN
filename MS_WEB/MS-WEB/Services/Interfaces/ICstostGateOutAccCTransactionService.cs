using MS_WEB.Data.Link;
using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateOutAccCTransactionService
    {
        public ValueTask<int?> CstostGateOutAccCTransactionAsync(List<MstPermission> mstPermissionList, CstostGateoutAccC gateOutAccC);
    }
}
