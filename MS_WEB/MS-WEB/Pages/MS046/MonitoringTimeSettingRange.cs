namespace MS_WEB.Pages.MS046
{
    public record MonitoringTimeSettingRange
    {
        public int Value { get; }
        public string Name { get; }

        private MonitoringTimeSettingRange(int value, string name)
        {
            Value = value;
            Name = name;
        }

        public static MonitoringTimeSettingRange CommonMethod { get; } = new(1, "共通方式");
        public static MonitoringTimeSettingRange IseBayMethod { get; } = new(2, "伊勢湾方式");

        public static List<MonitoringTimeSettingRange> Items
            => new()
            {
                CommonMethod,
                IseBayMethod,
            };
    }
}
