using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IYotWorkScheduleQueryService
    {
        public ValueTask<List<YotWorkSchedule>> FetchInByWorkStateCdAsync(string workStateCd);
        public ValueTask<List<YotWorkSchedule>> FetchInByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<bool> IsUsingSameContainerAsync(int containerInfoId);
        public ValueTask<YotWorkSchedule> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<bool> IsUsingSameForwardingContainerAsync(int containerInfoId);
    }
}
