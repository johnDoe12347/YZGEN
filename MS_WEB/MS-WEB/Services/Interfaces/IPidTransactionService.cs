using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IPidTransactionService
    {
        public ValueTask SavePidInformationAsync(MstNaccsPid naccsPid, MstPortschedule portschedule);
    }
}
