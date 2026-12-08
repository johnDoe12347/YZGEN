using MS_WEB.Data;
using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateOutAccETransactionService
    {
        public  ValueTask<string> CstostGateOutAccETransactionAsync(MstContainer mstContainer, List<MstPermission> permissionList, CstostGateoutAccE gateOutAccE, CstostGateoutAcc gateOutAcc, Func<string, string, string> validationMessage);
    }
}
