using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICcxTransactionService
    {
        public ValueTask SaveCcxInformationAsync(MstNaccsCcx naccsCcx, MstContainer mstContainer);
    }
}
