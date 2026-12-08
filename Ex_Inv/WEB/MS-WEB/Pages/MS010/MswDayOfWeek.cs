namespace MS_WEB.Pages.MS010
{
    [Flags]
    public enum MswDayOfWeek
    {
        Unknown = 0,
        Sunday = 1,
        Monday = 2,
        Tuesday = 4,
        Wednesday = 8,
        Thursday = 16,
        Friday = 32,
        Saturday = 64,
        Holiday = 128
    }
}
