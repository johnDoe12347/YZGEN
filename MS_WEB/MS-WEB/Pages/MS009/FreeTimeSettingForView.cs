namespace MS_WEB.Pages.MS009
{
    public record FreeTimeSettingForView
    {
        public FreeTimeSettingRange Range { get; set; }
        public DateTime? FreeTimeStartingDate { get; set; }
        public DateTime? FreeTimeEndDate { get; set; }
        public int FreeTimeDays { get; set; }
        public bool IsFTRAutomaticTransmission { get; set; }

        public FreeTimeSettingForView()
        {
            Range = FreeTimeSettingRange.SpecifiedBl;
            FreeTimeStartingDate = DateTime.Today;
            FreeTimeEndDate = null;
            FreeTimeDays = 0;
            IsFTRAutomaticTransmission = true;
        }
    }
}
