using MS_WEB.Data;
using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateInETransactionService
    {
        public ValueTask<string> SaveCstostGateInETransactionAsync(CstostGateinE gateOutAccE, MstContainer container, MstPermission permission, MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList, MsmPrinter printer, CstostGatein gateIn, Func<string, string, string> validationMessage);

    }
}
