using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmHolidayCommandService
    {
        public ValueTask SaveAsync(List<MsmHoliday> msmHolidays);
    }
}
