using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstForwardingDeleteTransactionService
    {
        public ValueTask DeleteAsync(List<MstForwarding> forwardingList, string operatorCd);
    }
}
