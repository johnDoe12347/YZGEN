using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstPortscheduleCommandService
    {
        public ValueTask SaveAsync(MstPortschedule portSchedule, string userName);
        public ValueTask DeleteAsync(MstPortschedule portSchedule, String userName);
        public ValueTask DeleteAsync(IEnumerable<MstPortschedule> portSchedules, String userName);
        public ValueTask SaveCooperativeShipOperationsAsync(List<MstPortschedule> portSchedules, string userName);
        public ValueTask DeleteCooperativeShipOperationsAsync(List<MstPortschedule> portSchedules, string userName);
    }
}
