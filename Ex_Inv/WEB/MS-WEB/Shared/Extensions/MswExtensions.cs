using MS_WEB.Pages.MS010;

namespace MS_WEB.Shared.Extensions
{
    public static class MswExtensions
    {
        public static IConfigurationRoot Configuration { get; set; }
        public static DateTime AddDays(this DateTime dtSelf, int value, MswDayOfWeek excludeDayOfWeek)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Shared/BusinessCalendar.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            if (value == 0) return dtSelf.Date;

            List<MswDate> calendar = new List<MswDate>();

            foreach (var item in Configuration.GetSection("BusinessCalendar").GetChildren())
            {
                calendar.Add(new MswDate() { Date = DateTime.Parse(item.Key), DayOfWeek = (MswDayOfWeek)int.Parse(item.Value) });
            }

            var targetRange = value > 0
                ? calendar.Where(d0 => d0.Date > dtSelf.Date)
                : calendar.Where(d0 => d0.Date < dtSelf.Date).Reverse();

            MswDate target = targetRange.Where(d1 => ((int)excludeDayOfWeek & (int)d1.DayOfWeek) == 0).Take(Math.Abs(value)).Last();

            return target.Date;
        }

        public static int GetDefaultFreeTime()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            return Convert.ToInt32(Configuration["DefaultFreeTime"].ToString());
        }
    }
}
