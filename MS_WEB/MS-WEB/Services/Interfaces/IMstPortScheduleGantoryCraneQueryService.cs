using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPortScheduleGantoryCraneQueryService
    {
        public ValueTask<List<MstPortScheduleGantoryCrane>> FetchByPortScheduleIdAsync(int portScheduleId);
    }
}
