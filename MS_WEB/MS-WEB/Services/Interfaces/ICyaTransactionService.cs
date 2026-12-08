using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICyaTransactionService
    {
        public ValueTask SaveCyaInformationAsync(MstNaccsCya naccsCya, MstContainer mstContainer);
    }
}
