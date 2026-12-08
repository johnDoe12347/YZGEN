using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IOvsTransactionService
    {
        public ValueTask SaveOvsAsync(MstNaccsOv naccsOvs, MstPortschedule mstPortschedule);
    }
}