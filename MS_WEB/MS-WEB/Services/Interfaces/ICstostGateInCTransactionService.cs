using MS_WEB.Data.Link;
using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICstostGateInCTransactionService
    {
        public ValueTask<int?> CstostGateInCTransactionAsync(MstPermission mstPermission, CstostGateinC gateInC);
    }
}
