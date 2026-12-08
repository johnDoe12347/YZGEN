using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface ICclTransactionService
    {
        public ValueTask SaveCclAsync(MstNaccsCcl naccsCcl, MstPortschedule selectedPortschedule);
    }
}
