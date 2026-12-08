namespace MS_WEB.Shared
{
    public record MeasurementUnitRange
    {
        public string MeasurementUnit { get; }
        public string UnitName { get; }

        private MeasurementUnitRange(string measurementUnit, string unitName)
        {
            MeasurementUnit = measurementUnit;
            UnitName = unitName;
        }

        public static MeasurementUnitRange CubicMeter { get; } = new("MTQ", "㎥");
        public static MeasurementUnitRange CubicFeet { get; } = new("FTQ", "ft³");
        public static MeasurementUnitRange FootBoardMedium { get; } = new("BFT", "BF");

        public static List<MeasurementUnitRange> Items { get; } = new()
            {
                CubicMeter,
                CubicFeet,
                FootBoardMedium,
            };

        public static MeasurementUnitRange Parse(string measurementUnit)
        {
            if (string.IsNullOrWhiteSpace(measurementUnit))
                throw new ArgumentException(nameof(measurementUnit));

            return Items.Single(x => x.MeasurementUnit == measurementUnit);
        }
    }
}
