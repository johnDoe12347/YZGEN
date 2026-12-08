using MS_WEB.Data;
using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateInFTransactionService
    {
        public ValueTask<string> SaveCstostGateInFTransactionAsync(CstostGateinF gateOutAccF, CstostGateinE cstostGateinE, MstContainer container, MstPermission permission, MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList, MsmPrinter printer, CstostGatein gateIn, Func<string, string, string> validationMessage);
        public ValueTask UpdateMstContainerAndMstPermissionAsync(MstContainer container, MstPermission permission);
    }
}
