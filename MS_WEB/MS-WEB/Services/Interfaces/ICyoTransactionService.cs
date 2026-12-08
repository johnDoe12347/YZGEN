using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICyoTransactionService
    {
        public ValueTask SaveCyoAsync(MstNaccsCyo mstNaccsDcc, MstContainer mstContainer);
    }
}
