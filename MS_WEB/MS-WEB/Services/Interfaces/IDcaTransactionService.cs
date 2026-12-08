using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IDcaTransactionService
    {
        public ValueTask SaveDcaInformationAsync(MstNaccsDca naccsDca, IEnumerable<MstPortschedule> schedules);
    }
}
