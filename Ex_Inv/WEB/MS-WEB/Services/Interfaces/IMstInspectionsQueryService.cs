using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstInspectionsQueryService
    {
        public ValueTask<MstInspection?> FetchByIdAsync(int id);
        public ValueTask<List<MstInspection>> FetchByPortScheduleIdAsync(int portScheduleId);
    }
}
