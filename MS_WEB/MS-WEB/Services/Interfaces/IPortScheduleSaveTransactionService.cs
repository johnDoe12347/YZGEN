using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IPortScheduleSaveTransactionService
    {
        public ValueTask SaveAsync(MstPortschedule portSchedule, List<MstPortScheduleGantoryCrane> portScheduleGantoryCraneList);
    }
}
