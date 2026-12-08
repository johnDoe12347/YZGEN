using MS_WEB.Data;
using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateOutTransactionService
    {
        public ValueTask<string> CstostGateOutTransactionAsync(MstContainer mstcontainer, List<MstPermission> mstPermissionList, CstostGateout gateOut, MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList, MsmPrinter printer, Func<string, string, string> validationMessage);
        public ValueTask<string> CstostGateOutTransactionAsync(CstostVanChg cstostVanChg, MstPermission permission, Func<string, string, string> validationMessage);
    }
}
