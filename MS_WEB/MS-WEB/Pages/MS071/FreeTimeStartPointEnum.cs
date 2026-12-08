namespace MS_WEB.Pages.MS071
{
    public class FreeTimeStartPointEnum
    {
        public static FreeTimeStartPoint None { get; } = new FreeTimeStartPoint(0, "指定なし");
        public static FreeTimeStartPoint CarryOutNextDay { get; } = new FreeTimeStartPoint(1, "貨物搬出日翌日より");
        public static FreeTimeStartPoint CarryOutDay { get; } = new FreeTimeStartPoint(2, "貨物搬出日より");

        public static IReadOnlyList<FreeTimeStartPoint> AllFreetimeStartPoints => new List<FreeTimeStartPoint>()
            {
                None,
                CarryOutNextDay,
                CarryOutDay
            };
    }

    public record class FreeTimeStartPoint
    {
        public int Type { get; }
        public string DisplayName { get; }

        public FreeTimeStartPoint(int type, string displayName)
        {
            Type = type;
            DisplayName = displayName;
        }
    }
}
