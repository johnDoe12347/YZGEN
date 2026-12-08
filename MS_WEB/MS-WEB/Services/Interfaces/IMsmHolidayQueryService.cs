using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmHolidayQueryService
    {
        public ValueTask<List<MsmHoliday>> FetchAllAsync();
        public ValueTask<List<MsmHoliday>> FetchByWorkingDateGateIn(DateTime workingDateGateIn);
        public ValueTask<bool> FetchByEta(DateTime eta);
        public ValueTask<List<MsmHoliday>> FetchLast14Days(DateTime systemDate);
    }
}
