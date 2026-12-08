namespace MS_WEB.Pages.MS009
{
    public record FreeTimeSettingRange
    {
        public int Value { get; }
        public string Name { get; }

        private FreeTimeSettingRange(int value, string name)
        {
            Value = value;
            Name = name;
        }

        public static FreeTimeSettingRange SpecifiedContainer { get; } = new(0, "指定したコンテナ");
        public static FreeTimeSettingRange SpecifiedBl { get; } = new(1, "指定したB/L");
        public static FreeTimeSettingRange VesselBulk { get; } = new(2, "本船一括");

        public static List<FreeTimeSettingRange> Items = new()
        {
            SpecifiedContainer,
            SpecifiedBl,
            VesselBulk,
        };

        public static FreeTimeSettingRange Parse(int value)
            => Items.Single(x => x.Value == value);

        public bool IsSpecifiedContainer => this == SpecifiedContainer;
        public bool IsSpecifiedBl => this == SpecifiedBl;
        public bool IsVesselBulk => this == VesselBulk;


    }
}
