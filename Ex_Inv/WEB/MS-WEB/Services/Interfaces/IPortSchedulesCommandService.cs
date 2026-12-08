using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IPortSchedulesCommandService
    {
        public ValueTask SaveAsync(MstPortschedule portschedule);
        public ValueTask DeleteAsync(MstPortschedule portschedule);
    }
}
