namespace MS_WEB.Pages.MS071
{

    public record DemurrageFreeTimeCulculationPoint
    {
        public int Type { get; }
        public string Name { get; }

        private DemurrageFreeTimeCulculationPoint(int type, string name)
        {
            Type = type;
            Name = name;
        }

        public static List<DemurrageFreeTimeCulculationPoint> Items
            => new()
            {
                CarryInDay,
                CarryInNextDay,
            };

        public static DemurrageFreeTimeCulculationPoint CarryInDay { get; } = new(1, "搬入日");
        public static DemurrageFreeTimeCulculationPoint CarryInNextDay { get; } = new(2, "搬入日翌日");
    }
}
