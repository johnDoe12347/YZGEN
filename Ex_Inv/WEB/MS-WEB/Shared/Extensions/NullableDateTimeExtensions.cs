namespace MS_WEB.Shared.Extensions
{
    public static class NullableDateTimeExtensions
    {
        public static string ToString(this DateTime? dateTime, string format)
            => dateTime.HasValue ? dateTime.Value.ToString(format) : "";
        public static string ToShortDateString(this DateTime? dateTime)
            => dateTime.HasValue ? dateTime.Value.ToShortDateString() : "";
        public static string ToDateString(this DateTime? dateTime)
            => dateTime.HasValue ? dateTime.Value.ToString("yyyy/MM/dd") : "";
        public static string ToShortDateTimeStringWithoutSeconds(this DateTime? dateTime)
            => dateTime.HasValue ? dateTime.Value.ToString("yyyy/MM/dd/HH:mm") : "";
    }
}
