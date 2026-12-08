using MS_WEB.Data;
using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateOutAccFTransactionService
    {
        public ValueTask<string> CstostGateOutAccFTransactionAsync(MstContainer mstcontainer, List<MstPermission> mstPermissionList, CstostGateoutAccF gateOutAccF, CstostGateoutAcc gateOutAcc, Func<string, string, string> validationMessage);
    }
}
