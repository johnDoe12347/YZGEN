using MS_WEB.Data.Cts;

namespace MS_WEB.Services.Interfaces
{
    public interface ICtstWorkScheduleQueryService
    {
        public ValueTask<CtstWorkSchedule> FindByContainerNo(string containerNo);
    }
}
