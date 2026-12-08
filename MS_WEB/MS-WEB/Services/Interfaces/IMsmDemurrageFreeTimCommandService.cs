using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDemurrageFreeTimeCommandService
    {
        public ValueTask SaveAsync(MsmDemurrageFreeTime demurrageFreeTime, string userName);
        public ValueTask DeleteAsync(MsmDemurrageFreeTime demurrageFreeTime,string userName);
    }
}
