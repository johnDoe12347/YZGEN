using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmHolidayListExtensions
    {
        public static List<string> FindByStartDateAndEndDateAsync(this List<MsmHoliday> msmHolidays, DateTime startDate, DateTime endDate)
        {
            return msmHolidays
                .Where(x =>
                    x.Date >= startDate
                    && x.Date <= endDate)
                .Select(h => h.Date.Value.ToString("yyyy/MM/dd"))
                .ToList();
        }

        public static bool FindHolidayDate(this List<MsmHoliday> msmHolidays, DateTime gateInDate)
        {
            return msmHolidays
                .Any(x =>
                    x.Date.Value.Date == gateInDate.Date);
        }
    }
}
