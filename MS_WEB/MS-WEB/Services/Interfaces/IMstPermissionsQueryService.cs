using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPermissionsQueryService
    {
        public ValueTask<MstPermission?> FetchByIdAsync(int id);
        public ValueTask<List<MstPermission>> FetchByPortScheduleIdAsync(int portScheduleId);
    }
}
